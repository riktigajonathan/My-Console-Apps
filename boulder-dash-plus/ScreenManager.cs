namespace boulder_dash_plus;

interface IScreen
{
    public void Enter();
    public void Exit();
    public void Update();
    public void Draw();
}

static class ScreenManager
{
    public static IScreen? CurrentScreen;

    public static void SwitchScreen(IScreen screen)
    {
        if (CurrentScreen != null) CurrentScreen.Exit();
        CurrentScreen = screen;
        CurrentScreen.Enter();
    }

    public static void Draw() { if (CurrentScreen != null) CurrentScreen.Draw(); }
    public static void Update() { if (CurrentScreen != null) CurrentScreen.Update(); }
}