namespace boulder_dash_plus;

using Raylib_cs;

static class TextureManager
{
    public static Dictionary<string, Texture2D> Sprites = new(StringComparer.OrdinalIgnoreCase);

    public static void LoadSprites(string folder = "Assets")
    {
        foreach (string file in Directory.EnumerateFiles(folder, "*.png", SearchOption.AllDirectories))
        {
            string key = Path.GetRelativePath(folder, file).Replace('\\', '/');
            Texture2D tex = Raylib.LoadTexture(file);
            Raylib.SetTextureFilter(tex, TextureFilter.Point);
            Sprites[key] = tex;
        }

        Console.WriteLine($"Loaded {Sprites.Count} textures");
    }
}