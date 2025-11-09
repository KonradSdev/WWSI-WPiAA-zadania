namespace FabrykaWojownika
{
    public class Konny : IWojownik
    {
        public string Nazwa{ get; set; }
        public int Siła { get; set; }
        public string Rodzaj { get; set; }
        public string Broń
        {
            get
            {
                return "lanca";
            }
        }

        public Konny(string nazwa, int siła, string rodzaj)
        {
            Nazwa = nazwa;
            Siła = siła;
            Rodzaj = rodzaj;
        }
        
    }
}
