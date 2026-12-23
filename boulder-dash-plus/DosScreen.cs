namespace boulder_dash_plus;

using System.Numerics;
using Raylib_cs;

static class DosScreen
{
    private static RenderTexture2D small, large;

    // call once, after InitWindow
    public static void Load()
    {
        small = Raylib.LoadRenderTexture(320, 200);
        large = Raylib.LoadRenderTexture(1600, 1200);
        Raylib.SetTextureFilter(small.Texture, TextureFilter.Point);
        Raylib.SetTextureFilter(large.Texture, TextureFilter.Bilinear);
    }

    public static void Begin() => Raylib.BeginTextureMode(small);

    public static void End()
    {
        Raylib.EndTextureMode();

        // render textures are upside down, hence the negative heights
        Raylib.BeginTextureMode(large);
        Raylib.DrawTexturePro(small.Texture, new Rectangle(0, 0, 320, -200),
            new Rectangle(0, 0, 1600, 1200), Vector2.Zero, 0, Color.White);
        Raylib.EndTextureMode();

        float scale = Math.Min(Raylib.GetScreenWidth() / 1600f, Raylib.GetScreenHeight() / 1200f);
        float width = 1600 * scale, height = 1200 * scale;
        var target = new Rectangle(
            (Raylib.GetScreenWidth() - width) / 2,
            (Raylib.GetScreenHeight() - height) / 2,
            width, height);

        Raylib.ClearBackground(Color.Black);
        Raylib.DrawTexturePro(large.Texture, new Rectangle(0, 0, 1600, -1200),
            target, Vector2.Zero, 0, Color.White);
    }
}