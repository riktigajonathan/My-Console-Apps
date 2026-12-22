namespace boulder_dash_plus;

using Raylib_cs;
using System.IO;

class TextureManager
{
    public static Dictionary<string, Texture2D> Sprites = new();

    public static void LoadSprites(string manifestPath = "Assets/assets-manifest.json")
    {
        var result = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(manifestPath)) return;

        foreach (string rawLine in File.ReadAllLines(manifestPath))
        {
            string relPath = rawLine.Trim().Replace('\\', '/');
            if (string.IsNullOrEmpty(relPath)) continue;

            if (!relPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;

            string fullAssetPath = $"Assets/{relPath}";
            Texture2D tex = Raylib.LoadTexture(fullAssetPath);
            Raylib.SetTextureFilter(tex, TextureFilter.Point);
            result[relPath] = tex;
        }

        Sprites = result;
    }
}