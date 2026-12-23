using boulder_dash_plus;
using Raylib_cs;

class Player : Tile, IKillable
{
    public bool IsDead { get; set; } = false;

    // kept between levels, like in the original
    private static char facing = 'R';
    private static int frame = 1;

    public Player() : base(Load($"player_{facing}{frame}"))
    {
        
    }

    public (int X, int Y) Direction;
    public bool ShiftHeld = false;

    // where the player is heading. same as X, Y when standing still
    public (int X, int Y) Target;

    // handles the key press queued since the last tick
    public void Act(World world)
    {
        if (Direction == (0, 0)) return;

        int newX = X + Direction.X, newY = Y + Direction.Y;
        Tile newTile = world[newX, newY];

        Animate();

        if (ShiftHeld)
        {
            // take dirt or a diamond without moving
            if (newTile is Diamond) world.CollectDiamond();
            if (newTile is Diamond or Dirt or DirtSnow) world.Set(new Empty(), newX, newY);
        }
        else if (newTile is Boulder or Bomb)
        {
            // pushing works in all four directions and happens at once
            int beyondX = newX + Direction.X, beyondY = newY + Direction.Y;

            if (world[beyondX, beyondY] is Empty)
            {
                world.Move(newTile, beyondX, beyondY);
                world.Move(this, newX, newY);
                Target = (newX, newY);
            }
        }
        else if (newTile is Exit)
        {
            if (world.Diamonds >= world.DiamondsRequired) world.LevelComplete = true;
        }
        else if (newTile is Empty or Dirt or DirtSnow or Diamond or Key or Door)
        {
            // only a request: the map changes in Commit, after physics
            Target = (newX, newY);
        }

        Direction = (0, 0);
        ShiftHeld = false;
    }

    // turns to face the key. every normal arrow press swaps frame,
    // even when the way is blocked. shift only turns
    private void Animate()
    {
        facing = Direction switch
        {
            (0, -1) => 'U',
            (0, 1) => 'D',
            (-1, 0) => 'L',
            _ => 'R'
        };

        if (!ShiftHeld) frame = 3 - frame;

        texture = Load($"player_{facing}{frame}");
    }

    // finishes a move, unless something got in the way
    public void Commit(World world)
    {
        if (Target == (X, Y)) return;

        Tile newTile = world[Target.X, Target.Y];
        bool canEnter = newTile is Empty or Dirt or DirtSnow;

        if (newTile is Diamond)
        {
            world.CollectDiamond();
            canEnter = true;
        }
        if (newTile is Key)
        {
            world.Keys["$%^".IndexOf(newTile.Symbol)]++;
            canEnter = true;
        }
        if (newTile is Door)
        {
            int color = "!@#".IndexOf(newTile.Symbol);

            if (world.Keys[color] > 0)
            {
                world.Keys[color]--;
                canEnter = true;
            }
        }

        if (canEnter)
        {
            world.Move(this, Target.X, Target.Y);
        }
        else
        {
            Target = (X, Y);
        }
    }

    // call every frame. the first press since the last tick wins,
    // and holding a key uses the normal key repeat, like in DOS
    public void CheckInput()
    {
        if (Direction != (0, 0)) return;

        if (Pressed(KeyboardKey.W) || Pressed(KeyboardKey.Up)) 
        {
            Direction = (0, -1);
        } 
        else if (Pressed(KeyboardKey.A) || Pressed(KeyboardKey.Left)) 
        {
            Direction = (-1, 0);
        } 
        else if (Pressed(KeyboardKey.S) || Pressed(KeyboardKey.Down)) 
        {
            Direction = (0, 1);
        } 
        else if (Pressed(KeyboardKey.D) || Pressed(KeyboardKey.Right)) 
        {
            Direction = (1, 0);
        }
        else
        {
            return;
        }

        ShiftHeld = Raylib.IsKeyDown(KeyboardKey.LeftShift) || Raylib.IsKeyDown(KeyboardKey.RightShift);
    }

    private static bool Pressed(KeyboardKey key) =>
        Raylib.IsKeyPressed(key) || Raylib.IsKeyPressedRepeat(key);

    // everything around the player turns into diamonds
    public void OnKilled(World world)
    {
        for (int x = Target.X - 1; x <= Target.X + 1; x++)
        {
            for (int y = Target.Y - 1; y <= Target.Y + 1; y++)
            {
                world.Set(new Diamond(), x, y);
            }
        }
    }
}