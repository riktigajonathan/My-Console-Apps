namespace boulder_dash_plus;

using System.Numerics;
using Raylib_cs;

abstract class FallingTile : Tile
{
    public bool IsFalling { get; private set; }

    protected FallingTile(Texture2D texture) : base(texture) { }

    public override void Update(World world)
    {
        Tile below = world[X, Y + 1];

        if (below is Empty || below is IKillable)
        {
            if (below is IKillable killable)
            {
                killable.Kill();
            }

            IsFalling = true;
            world.Move(this, X, Y + 1);
            return;
        }

        if (below is FallingTile)
        {
            if (CanRollTo(world, X - 1, Y))
            {
                IsFalling = true;
                world.Move(this, X - 1, Y);
                return;
            }

            if (CanRollTo(world, X + 1, Y))
            {
                IsFalling = true;
                world.Move(this, X + 1, Y);
                return;
            }
        }

        IsFalling = false;
    }

    private static bool CanRollTo(World world, int targetX, int targetY)
    {
        return world[targetX, targetY] is Empty && world[targetX, targetY + 1] is Empty;
    }
}