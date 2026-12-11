using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static PizzeriaIAL.Services;

namespace PizzeriaIAL.Pages
{
    public class ServizioCassaModel : PageModel
    {
        private readonly Services _Services;

        public ServizioCassaModel(Services Services)
        {
            _Services = Services;
        }

        public UTENTI LoginData { get; set; } = new();
        public List<OrdineCassaView> OrdiniDaPagare { get; set; } = new();
        public List<OrdineChiusoView> OrdiniChiusi { get; set; } = new();

        public async Task OnGetAsync()
        {
            OrdiniDaPagare = await _Services.GetOrdiniDaPagare();
            OrdiniChiusi = await _Services.GetOrdiniChiusi();

            if (TempData["Username"] is string username)
            {
                LoginData.username = username;
                LoginData.nome = TempData["Name"] as string ?? "";
                LoginData.cognome = TempData["Surname"] as string ?? "";
                TempData.Keep();
            }
        }

        // Metodo per gestire il pagamento di un ordine
        public async Task<IActionResult> OnPostPagaAsync(int idOrdine, int? idTavolo, decimal importo, string metodoPagamento)
        {
            await _Services.RegistraPagamento(idOrdine, idTavolo, importo, metodoPagamento);
            TempData["Successo"] = $"Pagamento di {importo:0.00}€ registrato! Ordine #{idOrdine} chiuso.";
            return RedirectToPage();
        }
    }
}
