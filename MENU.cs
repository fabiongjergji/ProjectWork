namespace PizzeriaIAL
{
    public class MENU
    {
        public int id_menu { get; set; }
        public string nome_menu { get; set; } = "";
        public string categoria { get; set; } = "";
        public decimal prezzo { get; set; }
        public string descrizione { get; set; } = "";
        public bool disponibile { get; set; }
    }
}