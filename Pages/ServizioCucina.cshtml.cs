using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static PizzeriaIAL.Services;

namespace PizzeriaIAL.Pages
{
    public class ServizioCucinaModel : PageModel
    {
        private readonly Services _Services;

        public ServizioCucinaModel(Services Services)
        {
            _Services = Services;
        }

        public UTENTI LoginData { get; set; } = new();
        public List<OrdineCucinaView> Ordini { get; set; } = new();

        public async Task OnGetAsync()
        {
            Ordini = await _Services.GetOrdiniCucina();

            if (TempData["Username"] is string username)
            {
                LoginData.username = username;
                LoginData.nome = TempData["Name"] as string ?? "";
                LoginData.cognome = TempData["Surname"] as string ?? "";
                TempData.Keep();
            }
        }

        public async Task<IActionResult> OnPostInPreparazioneAsync(int idOrdine)
        {
            await _Services.SegnaOrdineInPreparazione(idOrdine);
            TempData["Successo"] = $"Ordine #{idOrdine} segnato come In Preparazione!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostProntoAsync(int idOrdine)
        {
            await _Services.SegnaOrdinePronto(idOrdine);
            TempData["Successo"] = $"Ordine #{idOrdine} segnato come Pronto!";
            return RedirectToPage();
        }
    }
}