namespace FabrykaWojownika
{
    internal class Garnizon
    {      
        public IWojownik StwórzWojownikaNaMiaręNaszychMożliwości(string typ, string nazwa, int siła, string rodzaj)
        {
            switch (typ)
            {
                case "piechur":
                    {
                        return new Piechur(nazwa, siła, rodzaj);
                    }
                case "strzelec":
                    {
                        return new Strzelec(nazwa, siła, rodzaj);
                    }
                case "konny":
                    {
                        return new Konny(nazwa, siła, rodzaj);
                    }
                default:
                    {
                        return new Piechur(nazwa, siła, rodzaj);
                    }
            }
        }

    }
}