namespace boulder_dash_plus;

using System.Numerics;
using Raylib_cs;

class Program
{
    static void Main(string[] args)
    {
        const int screenWidth = 1280;
        const int screenHeight = 720;

        const int TILE_SIZE = 16; // move this to Tile.cs later
        const int TILE_HEIGHT = 12; // number of tiles to fit into renderHeight

        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
        Raylib.InitWindow(screenWidth, screenHeight, "raylib [core] example - 2d camera");

        Camera2D camera = new()
        {
            Target = Vector2.Zero,
            Offset = new Vector2(Raylib.GetRenderWidth() / 2.0f, Raylib.GetRenderHeight() / 2.0f),
            Rotation = 0.0f,
            Zoom = 1.0f
        };

        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            camera.Offset = new Vector2(Raylib.GetRenderWidth() / 2.0f, Raylib.GetRenderHeight() / 2.0f);
            camera.Zoom = Raylib.GetRenderHeight()/(float)(TILE_HEIGHT*TILE_SIZE);
            
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            Raylib.BeginMode2D(camera);

            Random rng = new();
            for (int i = 0; i < TILE_HEIGHT; i++)
            {
                var color = Color.FromHSV(rng.Next(0,360), 1f, 1f);
                Raylib.DrawRectangle(TILE_SIZE/2,i*TILE_SIZE-(TILE_SIZE*TILE_HEIGHT/2),TILE_SIZE,TILE_SIZE,color); 
            }
            
            Raylib.EndMode2D();

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}