namespace boulder_dash_plus;

interface IScreen
{
    public void Enter();
    public void Exit();
    public void Update();
    public void Draw();
}

class ScreenManager
{
    private IScreen? currentScrene;

    public void SwitchScreen(IScreen screen)
    {
        if (currentScrene == null) return;

        currentScrene.Exit();
        currentScrene = screen;
        currentScrene.Enter();
    }

    public void Draw() { if (currentScrene != null) currentScrene.Draw(); }
    public void Update() { if (currentScrene != null) currentScrene.Update(); }
}