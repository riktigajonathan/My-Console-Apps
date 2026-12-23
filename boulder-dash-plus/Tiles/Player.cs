using boulder_dash_plus;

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
}