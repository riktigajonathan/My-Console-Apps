using boulder_dash_plus;

class Diamond : FallingTile, IBreakable, IInteractable, IPushable
{
    public Diamond() : base(Load("diamond"))
    {
        
    }
}