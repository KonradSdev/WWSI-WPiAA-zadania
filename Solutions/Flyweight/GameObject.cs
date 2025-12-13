namespace TextureFactory_;
public class GameObject
{
    public string Name { get; private set; }

    private Texture _texture;

    public GameObject(string name, string textureFilename)
    {
        this.Name = name;

        this._texture = TextureFactory.GetInstance().GetTexture(textureFilename);
    }

    public void Draw()
    {
        Console.WriteLine($"- Rysowanie {Name}. Używa tekstury: {_texture.Filename}");
        _texture.DisplayInfo();
    }
}