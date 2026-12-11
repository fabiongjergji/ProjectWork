using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PizzeriaIAL.Pages
{
    public class CreaOrdineModel : PageModel
    {
        private readonly Services _Services;

        public CreaOrdineModel(Services Services)
        {
            _Services = Services;
        }

        public TAVOLI? TavoloSelezionato { get; set; }
        public List<MENU> MenuList { get; set; } = new();

        [BindProperty]
        public int IdTavolo { get; set; }
        [BindProperty]
        public int SelectedMenuId { get; set; }
        [BindProperty]
        public int Quantita { get; set; } = 1;
        [BindProperty]
        public string? Note { get; set; }


        // Metodo per gestire la richiesta GET quando si accede alla pagina
        public async Task<IActionResult> OnGetAsync(int idTavolo)
        {
            var tavoli = await _Services.GetTavoli();
            TavoloSelezionato = tavoli.FirstOrDefault(t => t.id_tavolo == idTavolo);

            if (TavoloSelezionato == null)
            {
                return RedirectToPage("/ServizioClienti");
            }

            IdTavolo = idTavolo;
            MenuList = await _Services.GetList();
            return Page();
        }

        // Metodo che serve per gestire la richiesta POST quando l'utente invia il modulo
        public async Task<IActionResult> OnPostAsync()
        {
            int idUtente = 1;

            await _Services.CreaOrdineTavolo(
                IdTavolo,
                idUtente,
                SelectedMenuId,
                Quantita,
                Note
            );

            TempData["Successo"] = "Prodotto aggiunto all'ordine!";
            return RedirectToPage("/CreaOrdine", new { idTavolo = IdTavolo });
        }
    }
}
