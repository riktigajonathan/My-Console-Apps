using boulder_dash_plus;

using Raylib_cs;
using System.Numerics;

class Game : IScreen
{
    const int GAME_HEIGHT = 12; // number of tiles to fit into renderHeight
    const int GAME_WIDTH = 6; // max number of tiles to show on renderWidth

    const int BAR_HEIGHT = 8;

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
        return new Vector2(player!.X + 0.5f, player.Y + 0.5f) * Tile.Size;
    }

    LevelPack levelPack;
    int levelIndex = 1;
    Tile[,] map;
    Player? player;

    public Game(LevelPack levelPack)
    {
        this.levelPack = levelPack;
        this.map = BuildMap();
    }

    public Tile[,] BuildMap()
    {
        Level level = levelPack.Levels[levelIndex];
        int height = level.Rows.Length;
        int width = level.Rows[0].Length;

        Tile[,] map = new Tile[width, height];

        for (int y = 0; y < height; y++) 
        {
            for (int x = 0; x < width; x++) 
            {
                Tile tile = Tile.FromChar(level.Rows[y][x]);
                tile.X = x;
                tile.Y = y;
                map[x, y] = tile;

                if (tile is Player) player = (Player)tile;
            }
        }

        return map;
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

        if (player != null)
        {
            camera.Target = GetPlayerCenter();
        }
    }

    public void Draw()
    {
        Raylib.ClearBackground(Color.Black);

        Raylib.BeginMode2D(camera);

        for (int row = 0; row < map.GetLength(0); row++)
        {
            for (int column = 0; column < map.GetLength(1); column++)
            {
                map[row,column].Draw();
            }
        }
        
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