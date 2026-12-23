using boulder_dash_plus;

class Bomb : Tile, IFallable, IBreakable
{
    public Bomb() : base(Load("bomb1"))
    {
        
    }
}