namespace boulder_dash_plus;

using Raylib_cs;

abstract class FallingTile : Tile
{
    protected FallingTile(Texture2D texture) : base(texture) { }

    public override void Update(World world)
    {
        if (world[X, Y + 1] is Empty)
            world.Move(this, X, Y + 1);
    }
}