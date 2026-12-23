namespace boulder_dash_plus;

using Raylib_cs;

class Program
{
    static void Main(string[] args)
    {
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);

        const int screenWidth = 960;
        const int screenHeight = 720;

        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
        Raylib.InitWindow(screenWidth, screenHeight, "Bomber och Bumlingar");
        DosScreen.Load(); // needs: using boulder_dash_plus;;

        TextureManager.LoadSprites();

        LevelPack? levelPack = Levels.LoadLevelPack();
        if (levelPack != null)
            ScreenManager.SwitchScreen(new Game(levelPack));

        while (!Raylib.WindowShouldClose())
        {   
            ScreenManager.Update();
            Raylib.BeginDrawing();
            ScreenManager.Draw();
            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}