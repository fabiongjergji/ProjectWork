using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PizzeriaIAL;

namespace PizzeriaIAL.Pages
{
    public class IndexModel : PageModel
    {
        private Services _Services;

        public IndexModel(Services Services)
        {
            _Services = Services;
        }

        public List<MENU> MenuList { get; set; } = new();

        [BindProperty]
        public UTENTI utente { get; set; } = new();

        public async Task OnGetAsync()
        {
            MenuList = await _Services.GetList();
        }

        // Metodo per gestire il login
        public async Task<IActionResult> OnPostAsync()
        {
            var validUtente = await _Services.GetUtente(utente.username, utente.password);
            if (validUtente is null)
            {
                ViewData["Errore"] = "Email e/o password sono errate!";
                return Page();
            }

            switch (validUtente.ruolo)
            {
                case "Cameriere":
                    TempData["Username"] = validUtente.username;
                    TempData["Name"] = validUtente.nome;
                    TempData["Surname"] = validUtente.cognome;
                    return RedirectToPage("/ServizioClienti");
                case "Cucina":
                    TempData["Username"] = validUtente.username;
                    TempData["Name"] = validUtente.nome;
                    TempData["Surname"] = validUtente.cognome;
                    return RedirectToPage("/ServizioCucina");
                case "Cassa":
                    TempData["Username"] = validUtente.username;
                    TempData["Name"] = validUtente.nome;
                    TempData["Surname"] = validUtente.cognome;
                    return RedirectToPage("/ServizioCassa");
                default:
                    ViewData["Errore"] = "Ruolo utente non riconosciuto.";
                    return Page();
            }
        }
    }
}
