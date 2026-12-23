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
    public static IScreen? CurrentScreen;

    public void SwitchScreen(IScreen screen)
    {
        if (CurrentScreen != null) CurrentScreen.Exit();
        CurrentScreen = screen;
        CurrentScreen.Enter();
    }

    public void Draw() { if (CurrentScreen != null) CurrentScreen.Draw(); }
    public void Update() { if (CurrentScreen != null) CurrentScreen.Update(); }
}