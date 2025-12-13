namespace TextureFactory_;
public class TextureFactory
{
    // Pula współdzielonych obiektów Flyweight.
    private Dictionary<string, Texture> _textures = new Dictionary<string, Texture>();

    // Wzorzec Singleton dla uproszczenia, by mieć jedną instancję Fabryki.
    private static TextureFactory _instance;

    private TextureFactory() { }

    public static TextureFactory GetInstance()
    {
        if (_instance == null)
        {
            _instance = new TextureFactory();
        }
        return _instance;
    }

    /// <summary>
    /// Pobiera współdzieloną teksturę lub tworzy nową, jeśli nie istnieje.
    /// </summary>
    public Texture GetTexture(string filename)
    {
        if (!_textures.ContainsKey(filename))
        {
            Console.WriteLine($"Factory: Tworzenie nowej instancji tekstury dla '{filename}'.");
            _textures.Add(filename, new Texture(filename));
        }
        else
        {
            Console.WriteLine($"Factory: Zwracanie istniejącej instancji tekstury dla '{filename}'.");
        }

        return _textures[filename];
    }

    public int GetTextureCount()
    {
        return _textures.Count;
    }
}
