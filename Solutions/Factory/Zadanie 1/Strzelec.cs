namespace FabrykaWojownika
{
    public class Strzelec: IWojownik
    {
        public string Nazwa{ get; set; }
        public int Siła { get; set; }
        public string Rodzaj { get; set; }
        public string Broń
        {
            get
            {
                return "łuk";
            }
        }

        public Strzelec(string nazwa, int siła, string rodzaj)
        {
            Nazwa = nazwa;
            Siła = siła;
            Rodzaj = rodzaj;
        }
        
    }
}
