namespace B_U1_W2_D4.Models
{
    public class DatiCinema
    {
        public static List<Biglietto> BigliettiVenduti = new List<Biglietto>();
        public static int GetTotaleSala(string sala)
        {
            return BigliettiVenduti.Count(b => b.Sala == sala);
        }
        public static int GetRidottiSala(string sala)
        {
            return BigliettiVenduti.Count(b => b.Sala == sala && b.Tipo == "Ridotto");
        }
        public static int GetInteriSala(string sala)
        {
            return BigliettiVenduti.Count(b => b.Sala == sala && b.Tipo == "Intero");
        }
    }
}
