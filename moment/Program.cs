using System.Linq;
using System.Numerics;
using Raylib_cs;

const int screenWidth = 400;
const int screenHeight = 400;

const int plankLength = 100;
const int plankWidth = 10;

float plankRotation = 0;
float plankRotationVelocity = 0;

List<Force> plankForces = [
    new Force(
        new Vector2(140, 100), 
        new Vector2(36,-100)
    )
];

const float amplification = 1000000;

Raylib.InitWindow(screenWidth, screenHeight, "Raylib Test");

var centerPoint = new Vector2(screenWidth / 2f, screenHeight / 2f);
while (!Raylib.WindowShouldClose())
{
    float dt = Raylib.GetFrameTime();

    foreach (Force force in plankForces.ToList())
    {
        // Vektor från rotationscentrum (centerPoint) till kraftens angreppspunkt
        Vector2 r = force.Position - centerPoint;

        // 2D-kryssprodukt (r × F) = vinkelrät kraftkomposant * hävarm (l)
        float torque = (r.X * force.Vector.Y) - (r.Y * force.Vector.X);

        float momentClockwise = torque * amplification;

        // Uppdatera vinkelhastigheten (skalat med frametiden)
        plankRotationVelocity += momentClockwise * dt;

        plankForces.Remove(force);
    }

    plankRotation += plankRotationVelocity * dt;

    plankRotationVelocity *= MathF.Pow(0.5f, dt);

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.BLACK);

    Raylib.DrawRectanglePro(
        new Rectangle(
            screenWidth / 2f,
            screenHeight / 2f,
            plankLength,
            plankWidth
        ),
        new Vector2(plankLength / 2f, plankWidth / 2f),
        plankRotation,
        Color.RED
    );

    Raylib.EndDrawing();
}

Raylib.CloseWindow();

struct Force
{
    public Vector2 Vector;
    public Vector2 Position;

    public Force(Vector2 v, Vector2 p)
    {
        Vector = v;
        Position = p;
    }
}