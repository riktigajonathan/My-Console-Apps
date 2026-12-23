namespace boulder_dash_plus;

using System.Numerics;
using Raylib_cs;

abstract class Tile
{
    public static int Size = 16; 
    public int X;
    public int Y;

    private readonly Texture2D texture;

    protected Tile(Texture2D texture)
    {
        this.texture = texture;
    }

    protected static Texture2D Load(string name) =>
        TextureManager.Sprites[$"Sprites/Objects/{name}.png"];

    public virtual void Draw()
    {
        Raylib.DrawTexture(texture, X*Size, Y*Size, Color.White);
    }

    public static Tile FromChar(char symbol) => symbol switch
    {
        ' ' => new Empty(),
        'G' => new Dirt(),
        'X' => new Brick(),
        'W' => new BrickBreakable(),
        'E' => new Exit(),
        'S' => new Player(),
        'B' => new Boulder(),
        'D' => new Diamond(),
        'Z' => new Bomb(),
        '$' => new Key(KeyColor.White),
        '%' => new Key(KeyColor.Red),
        '^' => new Key(KeyColor.Green),
        '!' => new Door(KeyColor.White),
        '@' => new Door(KeyColor.Red),
        '#' => new Door(KeyColor.Green),
        _ => throw new InvalidDataException($"Unknown tile '{symbol}'")
    };
}

interface IFallable
{
    public void Fall() { }
}

interface IBreakable
{
    public void Break() { }
}

interface IKillable
{
    public void Kill() { }
}

interface IInteractable
{
    public void Interact() { }
}