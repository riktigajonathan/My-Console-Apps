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

    float GetCameraZoom() =>
        Raylib.GetRenderHeight() / (float)(GAME_HEIGHT * Tile.Size + BAR_HEIGHT);
    Vector2 GetCameraOffset() =>
        new((Raylib.GetRenderWidth() - GAME_WIDTH * Tile.Size * GetCameraZoom()) / 2.0f, 0);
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
    int levelIndex = 0;
    int lives = 5;

    World world;
    float timer;
    float flash;
    bool deathSeen;

    public Game(LevelPack levelPack, int levelIndex = 0)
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

        int typed = Raylib.GetCharPressed();
        if (typed == '-') delay++;
        if (typed == '+' && delay > 2) delay--;

        if (world.Player!.IsDead)
        {
            UpdateDeath();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.F10))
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
            world.MovePurple();
        }

        if (Raylib.GetKeyPressed() != 0) LoseLife();
    }

    public void Draw()
    {
        Raylib.ClearBackground(flash > 0 ? Color.White : Color.Black);

        var view = GetView();

        Raylib.BeginMode2D(camera);
        world.Draw(view.X, view.Y, GAME_WIDTH, GAME_HEIGHT);
        Raylib.EndMode2D();

        // draw bar
        int barHeight = (int)(BAR_HEIGHT*camera.Zoom);
        int barY = Raylib.GetRenderHeight()-barHeight;

        Raylib.DrawRectangle(
            0,
            barY,
            Raylib.GetRenderWidth(), 
            barHeight, 
            Color.Black
        );
        Raylib.DrawTextEx(
            Raylib.GetFontDefault(),
            $"Diamanter: {world.Diamonds} av {world.DiamondsRequired}   Liv: {lives}   Bana: {levelIndex}",
            new Vector2(barHeight / 2, barY),
            21,
            2f,
            Color.SkyBlue
        );
    }

    public void Exit() {}
}
