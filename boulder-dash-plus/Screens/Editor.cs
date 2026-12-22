using boulder_dash_plus;

using Raylib_cs;
using System.Numerics;

class Editor : IScreen
{
    const int TILE_SIZE = 16; 

    const int GAME_HEIGHT = 12; // number of tiles to fit into renderHeight
    const int GAME_WIDTH = 6; // max number of tiles to show on renderWidth

    const int BAR_HEIGHT = 8;

    Camera2D camera;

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
    Camera2D CreateCamera() => new()
        {
            Target = Vector2.Zero,
            Offset = GetCameraOffset(),
            Rotation = 0.0f,
            Zoom = GetCameraZoom(),
        };

    public void Enter()
    {
        camera = CreateCamera();

        Raylib.SetTargetFPS(60);
    }

    public void Update()
    {
        camera.Zoom = GetCameraZoom();
        camera.Offset = GetCameraOffset();
    }

    public void Draw()
    {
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
    }

    public void Exit() {}
}