namespace boulder_dash_plus;

class Empty : Tile, IInteractable
{
    public Empty() : base(default) { }
    public override void Draw() { }
}