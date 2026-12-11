using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PizzeriaIAL;

namespace PizzeriaIAL.Pages
{
    public class ServizioClientiModel : PageModel
    {
        private readonly Services _Services;

        public ServizioClientiModel(Services Services)
        {
            _Services = Services;
        }

        public UTENTI LoginData { get; set; } = new();
        public List<TAVOLI> Tavoli { get; set; } = new();
        public List<MENU> MenuList { get; set; } = new();

        [BindProperty]
        public int SelectedTavoloId { get; set; }
        [BindProperty]
        public int SelectedMenuId { get; set; }
        [BindProperty]
        public int Quantita { get; set; } = 1;
        [BindProperty]
        public string? Note { get; set; }

        // Metodo per recuperare i dati di login dell'utente e i tavoli disponibili dal database
        public async Task OnGetAsync()
        {
            Tavoli = await _Services.GetTavoli();
            MenuList = await _Services.GetList();

            if (TempData["Username"] is string username)
            {
                LoginData.username = username;
                LoginData.nome = TempData["Name"] as string;
                LoginData.cognome = TempData["Surname"] as string;
                TempData.Keep();
            }
        }
    }
}
