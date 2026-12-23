namespace boulder_dash_plus;

using System.Numerics;
using Raylib_cs;

abstract class FallingTile : Tile
{
    public bool IsFalling { get; private set; }
    public int FallDistance { get; private set; }

    protected virtual int LethalFallDistance => 1;

    protected FallingTile(Texture2D texture) : base(texture) { }

    public override void Update(World world)
    {
        Tile below = world[X, Y + 1];

        bool isLethalFall = FallDistance > LethalFallDistance;

        if (below is Empty)
        {
            IsFalling = true;
            FallDistance++;
            world.Move(this, X, Y + 1);
            return;
        }

        if (below is IKillable killable && (IsFalling && FallDistance >= LethalFallDistance || isLethalFall))
        {
            OnLethalImpact(world, below);
            killable.Kill(world);
            world.Move(this, X, Y + 1);
            return;
        }

        if (IsFalling && FallDistance > LethalFallDistance)
        {
            OnLethalImpact(world, below);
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

        FallDistance = 0;
        IsFalling = false;
    }

    protected virtual void OnLethalImpact(World world, Tile target)
    {
        //
    }

    private static bool CanRollTo(World world, int targetX, int targetY)
    {
        return world[targetX, targetY] is Empty && world[targetX, targetY + 1] is Empty;
    }
}