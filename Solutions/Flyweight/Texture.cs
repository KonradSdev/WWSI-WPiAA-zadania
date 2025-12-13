namespace TextureFactory_;

public class Texture
{
    public string Filename { get; private set; }
    public string Data { get; private set; } // Symulacja danych tekstury

    public Texture(string filename)
    {
        this.Filename = filename;

        // Symulacja wczytywania tekstury z pliku
        Console.WriteLine($"\n--- ŁADOWANIE: Wczytano teksturę '{filename}' z pliku...");
        this.Data = $"Wczytane dane obrazu dla: {filename}";
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"[Tekstura: {Filename}]");
    }
}
