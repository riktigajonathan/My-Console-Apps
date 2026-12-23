namespace boulder_dash_plus;

using Raylib_cs;

class Door : Tile, IInteractable
{
    public KeyColor Color;

    public Door(KeyColor color) : base(LoadDoor(color))
    {
        Color = color;
    }

    public static Texture2D LoadDoor(KeyColor color)
    {
        switch (color)
        {
            case KeyColor.White:
                return Load("door_white");
            case KeyColor.Red:
                return Load("door_red");
            case KeyColor.Green:
                return Load("door_green");
        }

        // this line will never be run
        return new Texture2D();
    }
}