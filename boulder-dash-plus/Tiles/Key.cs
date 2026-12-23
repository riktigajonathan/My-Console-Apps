namespace boulder_dash_plus;

using Raylib_cs;

class Key : Tile, IInteractable
{
    public KeyColor Color;

    public Key(KeyColor color) : base(LoadKey(color))
    {
        Color = color;
    }

    public static Texture2D LoadKey(KeyColor color)
    {
        switch (color)
        {
            case KeyColor.White:
                return Load("key_white");
            case KeyColor.Red:
                return Load("key_red");
            case KeyColor.Green:
                return Load("key_green");
        }

        // this line will never be run
        return new Texture2D();
    }
}

enum KeyColor
{
    White = 0,
    Red, 
    Green,
}