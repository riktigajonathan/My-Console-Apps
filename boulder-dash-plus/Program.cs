namespace boulder_dash_plus;

using Raylib_cs;

class Program
{
    static void Main(string[] args)
    {
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);

        const int screenWidth = 1280;
        const int screenHeight = 720;

        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
        Raylib.InitWindow(screenWidth, screenHeight, "Boulder Dash Plus");

        TextureManager.LoadSprites();

        ScreenManager screenManager = new();
        screenManager.SwitchScreen(new Editor());

        while (!Raylib.WindowShouldClose())
        {   
            screenManager.Update();
            Raylib.BeginDrawing();
            screenManager.Draw();
            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}