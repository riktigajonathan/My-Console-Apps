using boulder_dash_plus;

using Raylib_cs;
using System.Numerics;

class Game : IScreen
{
    const int GAME_HEIGHT = 12; // number of tiles to fit into renderHeight
    const int GAME_WIDTH = 6; // max number of tiles to show on renderWidth

    const int BAR_HEIGHT = 8;

    const float TICK = 0.15f; // seconds per game step

    Camera2D camera;

    float GetCameraZoom() =>
        Raylib.GetRenderHeight() / (float)(GAME_HEIGHT * Tile.Size + BAR_HEIGHT);
    Vector2 GetCameraOffset()
    {
        float zoom = GetCameraZoom();
        float barScreenHeight = BAR_HEIGHT * zoom;
        return new(
            Raylib.GetRenderWidth() / 2.0f,
            (Raylib.GetRenderHeight() - barScreenHeight) / 2.0f
        );
    }
    Camera2D CreateCamera() => new()
        {
            Target = Vector2.Zero,
            Offset = GetCameraOffset(),
            Rotation = 0.0f,
            Zoom = GetCameraZoom(),
        };
    Vector2 GetPlayerCenter() 
    {
        return new Vector2(world.Player!.X + 0.5f, world.Player!.Y + 0.5f) * Tile.Size;
    }

    LevelPack levelPack;
    int levelIndex = 10;

    World world;
    float timer;

    public Game(LevelPack levelPack)
    {
        this.levelPack = levelPack;
        world = BuildWorld();
    }

    public World BuildWorld()
    {
        Level level = levelPack.Levels[levelIndex];
        int height = level.Rows.Length;
        int width = level.Rows[0].Length;

        World world = new World();
        Tile[,] map = new Tile[width, height];

        for (int y = 0; y < height; y++) 
        {
            for (int x = 0; x < width; x++) 
            {
                Tile tile = Tile.FromChar(level.Rows[y][x]);
                tile.X = x;
                tile.Y = y;
                map[x, y] = tile;

                if (tile is Player) world.Player = (Player)tile;
            }
        }

        world.Map = map;

        return world;
    }

    public void Enter()
    {
        camera = CreateCamera();

        if (world.Player != null)
        {
            camera.Target = GetPlayerCenter();
        }

        Raylib.SetTargetFPS(60);
    }

    public void Update()
    {
        world.Player?.CheckInput();

        timer += Raylib.GetFrameTime();
        if (timer >= TICK)
        {
            timer -= TICK;
            world.Tick();
        }

        camera.Zoom = GetCameraZoom();
        camera.Offset = GetCameraOffset();

        if (world.Player != null)
        {
            camera.Target = GetPlayerCenter();
        }
    }

    public void Draw()
    {
        Raylib.ClearBackground(Color.Black);

        Raylib.BeginMode2D(camera);
        world.Draw();
        Raylib.EndMode2D();

        // draw bar
        int barHeight = (int)(BAR_HEIGHT*camera.Zoom);
        int barY = Raylib.GetRenderHeight()-barHeight;

        Raylib.DrawRectangle(
            0,
            barY,
            Raylib.GetRenderWidth(), 
            barHeight, 
            Color.Blue
        );
    }

    public void Exit() {}
}