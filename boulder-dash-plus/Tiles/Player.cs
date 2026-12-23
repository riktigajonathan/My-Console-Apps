using boulder_dash_plus;
using Raylib_cs;

class Player : Tile, IKillable
{
    public Player() : base(Load("player_U1"))
    {
        
    }

    public (int X, int Y) Direction;

    public override void Update(World world)
    {
        if (Direction == (0, 0)) return;

        int newX = X + Direction.X, newY = Y + Direction.Y;
        if (world[newX, newY] is Empty or Dirt or Diamond)
            world.Move(this, newX, newY);

        Direction = (0, 0);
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
    }
}