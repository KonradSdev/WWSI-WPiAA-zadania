using FabrykaWojownika;

var garnizon = new Garnizon();
List<IWojownik> wojownicy = new();

Tuple<string, string, int, string>[] zamówienie = {
    new Tuple <string, string, int, string>("konny", "Grzegorz", 80, "Ork"),
    new Tuple <string, string, int, string>("konny", "Zbigniew", 60, "Człowiek"),
    new Tuple <string, string, int, string>("konny", "Ryszard", 99, "Taksówkarz"),
    new Tuple <string, string, int, string>("piechur", "Boromir", 20, "Człowiek"),
    new Tuple <string, string, int, string>("piechur", "Mieczysław", 99, "Arystokrata"),
    new Tuple <string, string, int, string>("piechur", "Geralt", 100, "Wiedźmin"),
    new Tuple <string, string, int, string>("strzelec", "Janusz", 15, "Chłop"),
    new Tuple <string, string, int, string>("strzelec", "Leon", 100, "Zawodowiec"),
    new Tuple <string, string, int, string>("strzelec", "John Wick", 100, "Specjalista do zadań specjalnych"),
    new Tuple <string, string, int, string>("strzelec", "Gienek", 2, "Osiedlowy mitoman")
};

foreach (var pozycja in zamówienie)
{
    wojownicy.Add(garnizon.StwórzWojownikaNaMiaręNaszychMożliwości(pozycja.Item1, pozycja.Item2, pozycja.Item3, pozycja.Item4));
}

foreach (var item in wojownicy)
{
    Console.WriteLine($"Cześć mam na imię {item.Nazwa} jestem {item.Rodzaj} i moja broń to {item.GetType()}");
}
