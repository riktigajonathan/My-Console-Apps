using boulder_dash_plus;

class Diamond : Tile, IFallable, IBreakable, IInteractable
{
    public Diamond() : base(Load("diamond"))
    {
        
    }
}