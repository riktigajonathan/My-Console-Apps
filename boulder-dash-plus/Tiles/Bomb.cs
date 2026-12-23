using boulder_dash_plus;

class Bomb : FallingTile, IBreakable, IPushable
{
    public Bomb() : base(Load("bomb1"))
    {
        
    }
}