namespace boulder_dash_plus;

using Raylib_cs;

abstract class FallingTile : Tile
{
    public bool IsFalling { get; private set; }

    protected FallingTile(Texture2D texture) : base(texture) { }

    public override void Update(World world)
    {
        IsFalling = world[X, Y + 1] is Empty;

        if (IsFalling)
            world.Move(this, X, Y + 1);
    }
}