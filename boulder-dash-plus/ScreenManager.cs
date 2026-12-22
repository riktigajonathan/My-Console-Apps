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
    private IScreen? currentScreen;

    public void SwitchScreen(IScreen screen)
    {
        if (currentScreen != null) currentScreen.Exit();
        currentScreen = screen;
        currentScreen.Enter();
    }

    public void Draw() { if (currentScreen != null) currentScreen.Draw(); }
    public void Update() { if (currentScreen != null) currentScreen.Update(); }
}