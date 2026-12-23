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

    public virtual void Update(World world) { }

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
        _ => new Empty()
    };
}

interface IBreakable
{
    void Break() { }
}

interface IKillable
{
    bool IsDead { get; set; }

    void Kill(World world)
    {
        if (IsDead) return;

        IsDead = true;
        OnKilled(world);
    }

    void OnKilled(World world) { }
}

interface IInteractable
{
    void Interact() { }
}

interface IPushable
{
    bool Push((int x, int y) direction, World world)
    {
        if (this is FallingTile { IsFalling: true }) return false;

        Tile self = (Tile)this;
        if (world[self.X + direction.x, self.Y + direction.y] is not Empty) return false;
        world.Move(self, direction);
        return true;
    }
}