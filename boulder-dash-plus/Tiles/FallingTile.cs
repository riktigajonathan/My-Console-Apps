namespace boulder_dash_plus;

using Raylib_cs;

abstract class FallingTile : Tile
{
    protected FallingTile(Texture2D texture) : base(texture) { }

    // one physics step. returns true if a bomb blast should end the pass
    public bool Fall(World world)
    {
        if (Y + 1 >= world.Height) return false;

        Tile below = world[X, Y + 1];

        if (below is Empty)
        {
            world.Move(this, X, Y + 1);
            return Land(world);
        }

        // only rolls off boulders, diamonds and bombs. right is tried first
        if (below is FallingTile)
        {
            foreach (int side in new[] { 1, -1 })
            {
                if (world[X + side, Y] is not Empty || world[X + side, Y + 1] is not Empty) continue;

                world.Move(this, X + side, Y + 1);
                if (world[X, Y + 1] == world.Player) world.KillPlayer();
                break;
            }
        }

        return false;
    }

    // called right after falling one step, to check what is underneath now
    private bool Land(World world)
    {
        int targetY = Y + 1;
        Tile target = world[X, targetY];

        if (target == world.Player)
        {
            world.KillPlayer();
        }
        else if (target is Monster or Bomb)
        {
            return world.ImpactExplosion(X, targetY);
        }
        else if (target is Diamond && this is Boulder)
        {
            world.Set(new Boulder(), X, targetY); // the diamond gets crushed
        }
        else if (this is Bomb && target is not Empty)
        {
            world.BombExplosion(X, targetY);
            return true;
        }

        return false;
    }
}
