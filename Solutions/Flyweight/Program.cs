using TextureFactory_;
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("--- START SYMULACJI SYSTEMU ZARZĄDZANIA TEKSTURAMI (FLYWEIGHT) ---");

        // Obiekt 1 - Drzewo (texture: tree.png)
        GameObject tree1 = new GameObject("Drzewo_1", "tree.png");

        // Obiekt 2 - Skała (texture: rock.png)
        GameObject rock1 = new GameObject("Skała_1", "rock.png");

        // Obiekt 3 - Inne drzewo, używające tej SAMEJ tekstury (tree.png)
        // Tekstura 'tree.png' NIE zostanie wczytana ponownie.
        GameObject tree2 = new GameObject("Drzewo_2","tree.png");

        // Obiekt 4: Kolejna skała, używające tej SAMEJ tekstury (rock.png)
        // Tekstura 'rock.png' NIE zostanie wczytana ponownie.
        GameObject rock2 = new GameObject("Skała_2", "rock.png");

        // Obiekt 5 - Woda (texture: water.png)
        GameObject water = new GameObject("Woda", "water.png");

        Console.WriteLine("\n--- RYSOWANIE OBIEKTÓW ---");
        tree1.Draw();
        rock1.Draw();
        tree2.Draw();
        rock2.Draw();
        water.Draw();

        Console.WriteLine("\n--- PODSUMOWANIE ---");
        // 5 obiektów GameObject, ale tylko 3 unikalne tekstury w pamięci.
        int totalObjects = 5;
        int uniqueTextures = TextureFactory.GetInstance().GetTextureCount();

        Console.WriteLine($"Liczba utworzonych obiektów w grze (GameObject): {totalObjects}");
        Console.WriteLine($"Liczba instancji wczytanych tekstur (Texture): {uniqueTextures}");
        Console.WriteLine($"Oszczędność: {totalObjects - uniqueTextures} potencjalnych obiektów tekstur nie zostało utworzonych.");
        Console.WriteLine("------------------------------------------------------------------");
    }
}