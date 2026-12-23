using System.ComponentModel;
using boulder_dash_plus;
using Raylib_cs;

class Player : Tile, IKillable
{
    public Player() : base(Load("player_U1"))
    {
        
    }

    public (int X, int Y) Direction;
    public bool ShiftHeld = false;

    public override void Update(World world)
    {
        if (Direction == (0, 0))
        {
            ShiftHeld = false;
            return;
        }

        int newX = X + Direction.X, newY = Y + Direction.Y;
        Tile newTile = world[newX, newY];
        
        bool openTile = newTile is Empty;

        if (newTile is IInteractable interactable)
        {
            interactable.Interact();
            openTile = true;
        }
        if (newTile is IPushable pushable)
        {
            openTile = pushable.Push(Direction, world);
        }

        if (openTile)
        {
            if (!ShiftHeld)
            {
                world.Move(this, newX, newY);
            } 
            else
            {
                world.Set(new Empty(), newX, newY);
            }
        }

        Direction = (0, 0);
        ShiftHeld = false;
    }

    public void CheckInput()
    {
        if (Raylib.IsKeyDown(KeyboardKey.W) || Raylib.IsKeyDown(KeyboardKey.Up)) 
        {
            Direction = (0, -1);
        } 
        else if (Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left)) 
        {
            Direction = (-1, 0);
        } 
        else if (Raylib.IsKeyDown(KeyboardKey.S) || Raylib.IsKeyDown(KeyboardKey.Down)) 
        {
            Direction = (0, 1);
        } 
        else if (Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right)) 
        {
            Direction = (1, 0);
        }

        if (Raylib.IsKeyDown(KeyboardKey.LeftShift) || Raylib.IsKeyDown(KeyboardKey.RightShift))
        {
            ShiftHeld = true;
        }
    }

    public void Kill ()
    {
        System.Console.WriteLine("You died!");
        // temporary instant restart
        LevelPack? levelPack = Levels.LoadLevelPack();
        if (levelPack != null)
            ScreenManager.SwitchScreen(new Game(levelPack));
    }
}