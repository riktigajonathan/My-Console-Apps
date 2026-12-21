namespace boulder_dash_plus;

using System.Numerics;
using Raylib_cs;

class Program
{
    static void Main(string[] args)
    {
        const int screenWidth = 800;
        const int screenHeight = 450;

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
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            Raylib.BeginMode2D(camera);

            //

            Raylib.EndMode2D();

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}