using Dapper;

namespace PizzeriaIAL
{
    public class Services
    {
        private readonly DbServices _db;
        public Services(DbServices db)
        {
            _db = db;
        }

        // Metodo per ottenere il menu
        public async Task<List<MENU>> GetList()
        {
            var conn = await _db.GetConnection();
            var results = await conn.QueryAsync<MENU>("SELECT * FROM MENU");
            return results.ToList();
        }

        // Metodo per ottenere gli utenti
        public async Task<UTENTI?> GetUtente(string username, string password)
        {
            var conn = await _db.GetConnection();
            return await conn.QuerySingleOrDefaultAsync<UTENTI>(
                "SELECT * FROM UTENTI WHERE username = @Username AND password = @Password",
                new { Username = username, Password = password });
        }

        // Metodo per ottenere i tavoli
        public async Task<List<TAVOLI>> GetTavoli()
        {
            var conn = await _db.GetConnection();
            var results = await conn.QueryAsync<TAVOLI>(
                "SELECT * FROM TAVOLI ORDER BY id_tavolo");
            return results.ToList();
        }

        // Metodo per ottenere gli ingredienti
        public async Task<List<INGREDIENTI>> GetIngredienti()
        {
            var conn = await _db.GetConnection();
            var results = await conn.QueryAsync<INGREDIENTI>(
                "SELECT * FROM INGREDIENTI WHERE disponibile = 1 ORDER BY nome_ingrediente");
            return results.ToList();
        }

        public async Task CreaOrdineTavolo(int idTavolo, int idUtente, int idMenu, int quantita, string? note)
        {
            var conn = await _db.GetConnection();

            // 1. Prendi il prezzo del prodotto dal MENU
            var prezzoUnitario = await conn.QuerySingleAsync<decimal>(
                "SELECT prezzo FROM MENU WHERE id_menu = @IdMenu;",
                new { IdMenu = idMenu });

            // 2. Controlla se il tavolo ha già un ordine attivo (non ancora pagato)
            var idOrdine = await conn.QueryFirstOrDefaultAsync<int?>(@"
        SELECT TOP 1 o.id_ordine
        FROM ORDINI o
        JOIN OrdiniTavoli ot ON o.id_ordine = ot.id_ordine
        WHERE ot.id_tavolo = @IdTavolo
          AND o.stato <> 'Pagato e chiuso'
        ORDER BY o.data_ordine DESC;",
                new { IdTavolo = idTavolo });

            if (idOrdine == null)
            {
                // Crea un nuovo ordine e collegalo al tavolo
                idOrdine = await conn.QuerySingleAsync<int>(@"
            INSERT INTO ORDINI (stato, id_utente)
            OUTPUT INSERTED.id_ordine
            VALUES ('Inviato in cucina', @IdUtente);",
                    new { IdUtente = idUtente });

                await conn.ExecuteAsync(@"
            INSERT INTO OrdiniTavoli (id_ordine, id_tavolo)
            VALUES (@IdOrdine, @IdTavolo);",
                    new { IdOrdine = idOrdine.Value, IdTavolo = idTavolo });

                await conn.ExecuteAsync(
                    "UPDATE TAVOLI SET stato = 'Occupato' WHERE id_tavolo = @IdTavolo;",
                    new { IdTavolo = idTavolo });
            }
            else
            {
                // Se l'ordine esiste già, assicurati che risulti da preparare in cucina
                await conn.ExecuteAsync(
                    "UPDATE ORDINI SET stato = 'Inviato in cucina' WHERE id_ordine = @IdOrdine;",
                    new { IdOrdine = idOrdine.Value });
            }

            // 3. Inserisci la riga nell'ordine
            await conn.ExecuteAsync(@"
        INSERT INTO RigheOrdine (id_ordine, id_menu, quantita, note, prezzo_unitario)
        VALUES (@IdOrdine, @IdMenu, @Quantita, @Note, @PrezzoUnitario);",
                new
                {
                    IdOrdine = idOrdine.Value,
                    IdMenu = idMenu,
                    Quantita = quantita,
                    Note = note,
                    PrezzoUnitario = prezzoUnitario
                });   
        }

        // Modelli di supporto per Cucina e Cassa
        public class OrdineCucinaView
        {
            public int id_ordine { get; set; }
            public string numero_tavolo { get; set; } = "";
            public DateTime data_ordine { get; set; }
            public string stato { get; set; } = "";
            public string nome_menu { get; set; } = "";
            public int quantita { get; set; }
            public string? note { get; set; }
        }

        public class OrdineCassaView
        {
            public int id_ordine { get; set; }
            public int? id_tavolo { get; set; }
            public string numero_tavolo { get; set; } = "";
            public string dettaglio_prodotti { get; set; } = "";
            public DateTime data_ordine { get; set; }
            public string stato { get; set; } = "";
            public decimal totale { get; set; }
        }

        public class OrdineChiusoView
        {
            public int id_ordine { get; set; }
            public string numero_tavolo { get; set; } = "";
            public string dettaglio_prodotti { get; set; } = "";
            public string metodo_pagamento { get; set; } = "";
            public DateTime data_pagamento { get; set; }
            public decimal importo { get; set; }
        }

        // 1. CUCINA: Prende gli ordini da preparare
        public async Task<List<OrdineCucinaView>> GetOrdiniCucina()
        {
            var conn = await _db.GetConnection();
            var sql = @"
        SELECT 
            o.id_ordine,
            ISNULL(t.numero_tavolo, ' ') AS numero_tavolo,
            o.data_ordine,
            o.stato,
            m.nome_menu,
            ro.quantita,
            ro.note
        FROM ORDINI o
        JOIN RigheOrdine ro ON o.id_ordine = ro.id_ordine
        JOIN MENU m ON ro.id_menu = m.id_menu
        LEFT JOIN OrdiniTavoli ot ON o.id_ordine = ot.id_ordine
        LEFT JOIN TAVOLI t ON ot.id_tavolo = t.id_tavolo
        WHERE o.stato IN ('Creato', 'Inviato in cucina', 'In preparazione')
        ORDER BY o.data_ordine ASC;";

            var results = await conn.QueryAsync<OrdineCucinaView>(sql);
            return results.ToList();
        }

        // 2. CUCINA: Cambia stato dell'ordine in 'In preparazione'
        public async Task SegnaOrdineInPreparazione(int idOrdine)
        {
            var conn = await _db.GetConnection();
            await conn.ExecuteAsync(
                "UPDATE ORDINI SET stato = 'In preparazione' WHERE id_ordine = @IdOrdine;",
                new { IdOrdine = idOrdine });
        }

        // 3. CUCINA: Cambia stato dell'ordine in 'Pronto'
        public async Task SegnaOrdinePronto(int idOrdine)
        {
            var conn = await _db.GetConnection();
            await conn.ExecuteAsync(
                "UPDATE ORDINI SET stato = 'Pronto' WHERE id_ordine = @IdOrdine;",
                new { IdOrdine = idOrdine });
        }

        // 4. CASSA: Prende gli ordini non ancora pagati con il totale calcolato
        public async Task<List<OrdineCassaView>> GetOrdiniDaPagare()
        {
            var conn = await _db.GetConnection();
            var sql = @"
        SELECT 
            o.id_ordine,
            t.id_tavolo,
            ISNULL(t.numero_tavolo, ' ') AS numero_tavolo,
            STRING_AGG(CONCAT(ro.quantita, ' x ', m.nome_menu), ', ') AS dettaglio_prodotti,
            o.data_ordine,
            o.stato,
            SUM(ro.quantita * ro.prezzo_unitario) AS totale
        FROM ORDINI o
        JOIN RigheOrdine ro ON o.id_ordine = ro.id_ordine
        JOIN MENU m ON ro.id_menu = m.id_menu
        LEFT JOIN OrdiniTavoli ot ON o.id_ordine = ot.id_ordine
        LEFT JOIN TAVOLI t ON ot.id_tavolo = t.id_tavolo
        WHERE o.stato <> 'Pagato e chiuso'
        GROUP BY o.id_ordine, t.id_tavolo, t.numero_tavolo, o.data_ordine, o.stato
        ORDER BY o.data_ordine ASC;";

            var results = await conn.QueryAsync<OrdineCassaView>(sql);
            return results.ToList();
        }

        // 5. CASSA: Registra pagamento, chiude l'ordine e libera il tavolo
        public async Task RegistraPagamento(int idOrdine, int? idTavolo, decimal importo, string metodoPagamento)
        {
            var conn = await _db.GetConnection();

            await conn.ExecuteAsync(@"
        INSERT INTO PAGAMENTI (id_ordine, importo, metodo_pagamento, stato)
        VALUES (@IdOrdine, @Importo, @Metodo, 'Pagato');",
                new { IdOrdine = idOrdine, Importo = importo, Metodo = metodoPagamento });

            await conn.ExecuteAsync(
                "UPDATE ORDINI SET stato = 'Pagato e chiuso' WHERE id_ordine = @IdOrdine;",
                new { IdOrdine = idOrdine });

            if (idTavolo.HasValue)
            {
                await conn.ExecuteAsync(
                    "UPDATE TAVOLI SET stato = 'Libero' WHERE id_tavolo = @IdTavolo;",
                    new { IdTavolo = idTavolo.Value });
            }
        }

        // Storico ordini chiusi
        public async Task<List<OrdineChiusoView>> GetOrdiniChiusi()
        {
            var conn = await _db.GetConnection();
            var sql = @"
        SELECT 
            o.id_ordine,
            ISNULL(t.numero_tavolo, ' ') AS numero_tavolo,
            STRING_AGG(CONCAT(ro.quantita, 'x ', m.nome_menu), ', ') AS dettaglio_prodotti,
            p.metodo_pagamento,
            p.data_pagamento,
            p.importo
        FROM ORDINI o
        JOIN PAGAMENTI p ON o.id_ordine = p.id_ordine
        JOIN RigheOrdine ro ON o.id_ordine = ro.id_ordine
        JOIN MENU m ON ro.id_menu = m.id_menu
        LEFT JOIN OrdiniTavoli ot ON o.id_ordine = ot.id_ordine
        LEFT JOIN TAVOLI t ON ot.id_tavolo = t.id_tavolo
        WHERE o.stato = 'Pagato e chiuso'
        GROUP BY o.id_ordine, t.numero_tavolo, p.metodo_pagamento, p.data_pagamento, p.importo
        ORDER BY p.data_pagamento DESC;";

            var results = await conn.QueryAsync<OrdineChiusoView>(sql);
            return results.ToList();
        }
    }
}