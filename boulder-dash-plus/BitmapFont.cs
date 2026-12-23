namespace boulder_dash_plus;

using System.Numerics;
using Raylib_cs;

static class BitmapFont
{
    public static void Draw(string text, int x, int y, int scale, Color color)
    {
        Texture2D font = TextureManager.Sprites["bomber_font.png"];

        foreach (char c in text)
        {
            // the font uses the DOS character order
            int code = c switch
            {
                'å' => 134, 'ä' => 132, 'ö' => 148,
                'Å' => 143, 'Ä' => 142, 'Ö' => 153,
                'é' => 130,
                < (char)128 => c,
                _ => '?'
            };

            var source = new Rectangle(code % 16 * 8, code / 16 * 8, 8, 8);
            var target = new Rectangle(x, y, 8 * scale, 8 * scale);
            Raylib.DrawTexturePro(font, source, target, Vector2.Zero, 0, color);
            x += 8 * scale;
        }
    }
}