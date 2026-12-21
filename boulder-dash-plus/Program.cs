namespace boulder_dash_plus;

using System.Numerics;
using Raylib_cs;

class Program
{
    static void Main(string[] args)
    {
        const int screenWidth = 1280;
        const int screenHeight = 720;
        
        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
        Raylib.InitWindow(screenWidth, screenHeight, "Boulder Dash Plus");

        const int TILE_SIZE = 16; // move this to Tile.cs later

        const int GAME_HEIGHT = 12; // number of tiles to fit into renderHeight
        const int GAME_WIDTH = 6; // max number of tiles to show on renderWidth

        const int BAR_HEIGHT = 8;

        float GetCameraZoom() =>
        Raylib.GetRenderHeight() / (float)(GAME_HEIGHT * TILE_SIZE + BAR_HEIGHT);
        Vector2 GetCameraOffset()
        {
            float zoom = GetCameraZoom();
            float barScreenHeight = BAR_HEIGHT * zoom;
            return new(
                Raylib.GetRenderWidth() / 2.0f,
                (Raylib.GetRenderHeight() - barScreenHeight) / 2.0f
            );
        }
        Camera2D camera = new()
        {
            Target = Vector2.Zero,
            Offset = GetCameraOffset(),
            Rotation = 0.0f,
            Zoom = GetCameraZoom(),
        };

        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            camera.Zoom = GetCameraZoom();
            camera.Offset = GetCameraOffset();
            
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            Raylib.BeginMode2D(camera);

            Random rng = new();
            for (int i = 0; i < GAME_HEIGHT; i++)
            {
                var color = Color.FromHSV(rng.Next(0,360), 1f, 1f);
                Raylib.DrawRectangle(-TILE_SIZE/2,i*TILE_SIZE-(TILE_SIZE*GAME_HEIGHT/2),TILE_SIZE,TILE_SIZE,color); 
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

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}