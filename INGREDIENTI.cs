namespace PizzeriaIAL
{
    public class INGREDIENTI
    {
        public int id_ingrediente { get; set; }
        public string nome_ingrediente { get; set; } = "";
        public string unita_misura { get; set; } = "";
        public decimal quantita { get; set; }
        public bool disponibile { get; set; }
    }
}