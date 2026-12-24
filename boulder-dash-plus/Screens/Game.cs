using boulder_dash_plus;

using Raylib_cs;
using System.Numerics;

class Game : IScreen
{
    const int GAME_HEIGHT = 12; // number of tiles to fit into renderHeight
    const int GAME_WIDTH = 20; // number of tiles to show on renderWidth

    const int BAR_HEIGHT = 8;

    const float BIOS_TICK = 1f / 18.2065f; // the DOS timer
    const int LAST_LEVEL = 35; // index 0 is the demo level

    int delay = 2; // BIOS ticks per game step, 2 is fastest

    Camera2D camera;

    float GetCameraZoom() => Math.Max(1, Math.Min(
        Raylib.GetRenderWidth() / 320,
        Raylib.GetRenderHeight() / 200));

    // centers the 320x200 screen in the window
    Vector2 GetCameraOffset()
    {
        int zoom = (int)GetCameraZoom();
        return new(
            (Raylib.GetRenderWidth() - 320 * zoom) / 2,
            (Raylib.GetRenderHeight() - 200 * zoom) / 2
        );
    }

    Camera2D CreateCamera() => new()
        {
            Target = Vector2.Zero,
            Offset = GetCameraOffset(),
            Rotation = 0.0f,
            Zoom = GetCameraZoom(),
        };

    // top left tile of the view. moves in whole tiles
    (int X, int Y) GetView() => (
        Math.Clamp(world.Player!.X - 10, 0, world.Width - GAME_WIDTH),
        Math.Clamp(world.Player!.Y - 6, 0, world.Height - GAME_HEIGHT)
    );

    LevelPack levelPack;
    int levelIndex;
    int lives = 5;

    World world;
    float timer;
    float flash;
    bool deathSeen;

    public Game(LevelPack levelPack, int levelIndex = 1)
    {
        this.levelPack = levelPack;
        this.levelIndex = levelIndex;
        world = BuildWorld();
    }

    public World BuildWorld()
    {
        Level level = levelPack.Levels[levelIndex];
        int height = level.Rows.Length;
        int width = level.Rows[0].Length;

        World world = new World();
        world.DiamondsRequired = level.DiamondsRequired;
        Tile[,] map = new Tile[width, height];

        for (int y = 0; y < height; y++) 
        {
            for (int x = 0; x < width; x++) 
            {
                Tile tile = Tile.FromChar(level.Rows[y][x]);
                tile.Symbol = level.Rows[y][x];
                tile.X = x;
                tile.Y = y;
                map[x, y] = tile;

                if (tile is Player player)
                {
                    player.Target = (x, y);
                    world.Player = player;
                }
            }
        }

        world.Map = map;
        world.FindMonsters();

        return world;
    }

    void Restart()
    {
        world = BuildWorld();
        timer = 0;
        deathSeen = false;
    }

    void LoseLife()
    {
        lives--;

        if (lives <= 0) // game over: start from the beginning
        {
            lives = 5;
            levelIndex = 1;
        }

        Restart();
    }

    public void Enter()
    {
        camera = CreateCamera();

        Raylib.SetTargetFPS(60);
    }

    public void Update()
    {
        camera.Zoom = GetCameraZoom();
        camera.Offset = GetCameraOffset();
        flash -= Raylib.GetFrameTime();
        timer += Raylib.GetFrameTime();

        Notifications.Update();

        int typed = Raylib.GetCharPressed();
        if (typed == '-')
        {
            delay++;
            Notifications.Add($"Speed set to {Math.Round(2.0/delay, 2)}x", 1.8f);
        } 
        if (typed == '+' && delay > 2)
        {
            delay--;
            Notifications.Add($"Speed set to {Math.Round(2.0/delay, 2)}x", 1.8f);
        }
        
        // level switcher
        if (Raylib.IsKeyPressed(KeyboardKey.K))
        {
            levelIndex = levelIndex < LAST_LEVEL ? levelIndex + 1 : 1;
            Notifications.Add($"Level switched to {levelIndex}", 1.8f);
            lives = 5;
            Restart();
        }
        if (Raylib.IsKeyPressed(KeyboardKey.J))
        {
            levelIndex = levelIndex > 1 ? levelIndex - 1 : LAST_LEVEL;
            Notifications.Add($"Level switched to {levelIndex}", 1.8f);
            lives = 5;
            Restart();
        }

        if (world.Player!.IsDead)
        {
            UpdateDeath();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.F10) || Raylib.IsKeyPressed(KeyboardKey.R))
        {
            LoseLife();
        }
        else
        {
            world.Player.CheckInput();

            if (timer >= delay * BIOS_TICK)
            {
                timer -= delay * BIOS_TICK;
                world.Tick();
            }

            if (world.QuotaJustReached)
            {
                world.QuotaJustReached = false;
                flash = 0.1f;
            }

            if (world.LevelComplete)
            {
                levelIndex = levelIndex < LAST_LEVEL ? levelIndex + 1 : 1;
                Restart();
            }
        }

        var view = GetView();
        camera.Target = new Vector2(view.X, view.Y) * Tile.Size;
    }

    // the world keeps running until a key is pressed
    void UpdateDeath()
    {
        if (!deathSeen)
        {
            while (Raylib.GetKeyPressed() != 0) { } // ignore keys already queued
            deathSeen = true;
            timer = 0;
            return;
        }

        world.Physics();

        if (timer >= 3 * BIOS_TICK)
        {
            timer = 0;
            world.AgeSparks();
            world.MoveGreenAndRed();
            world.MovePink();
        }

        if (Raylib.GetKeyPressed() != 0) LoseLife();
    }

    public void Draw()
    {
        DosScreen.Begin();
        Raylib.ClearBackground(flash > 0 ? Color.White : Color.Black);

        var view = GetView();
        var camera = new Camera2D { Target = new Vector2(view.X, view.Y) * Tile.Size, Zoom = 1 };

        Raylib.BeginMode2D(camera);
        world.Draw(view.X, view.Y, GAME_WIDTH, GAME_HEIGHT);
        Raylib.EndMode2D();

        DrawBar();
        DosScreen.End();
    }

    void DrawBar()
    {
        Color cyan = new Color(85, 255, 255, 255);
        Color yellow = new Color(255, 255, 85, 255);

        Raylib.DrawRectangle(0, 192, 320, 8, Color.Black);

        BitmapFont.Draw("Diamanter:", 0, 193, 1, cyan);
        BitmapFont.Draw($"{world.Diamonds}", 88, 193, 1, yellow);
        BitmapFont.Draw("av", 120, 193, 1, cyan);
        BitmapFont.Draw($"{world.DiamondsRequired}", 144, 193, 1, yellow);

        Notifications.Draw();

        // keys you are holding
        string[] keyNames = { "icon_key_white", "icon_key_red", "icon_key_green" };
        int keyX = 176;

        for (int color = 0; color < 3; color++)
        {
            if (world.Keys[color] == 0) continue;

            Raylib.DrawTexture(Icon(keyNames[color]), keyX, 193, Color.White);
            keyX += 16;
        }

        // spare lives, from the right edge
        for (int i = 0; i < lives - 1; i++)
        {
            Raylib.DrawTexture(Icon("icon_head"), 313 - i * 8, 193, Color.White);
        }
    }

    static Texture2D Icon(string name) =>
        TextureManager.Sprites[$"Sprites/Icons/{name}.png"];

    public void Exit() {}
}
