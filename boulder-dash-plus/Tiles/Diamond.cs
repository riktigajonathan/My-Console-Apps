using boulder_dash_plus;

class Diamond : FallingTile, IBreakable, IInteractable
{
    public Diamond() : base(Load("diamond"))
    {
        
    }
}