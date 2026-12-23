namespace boulder_dash_plus;

enum MonsterKind { Green, Red, Pink }

class Monster : Tile
{
    public MonsterKind Kind { get; }
    public bool IsDead;

    // 0 = up, 1 = right, 2 = down, 3 = left (clockwise)
    private int facing = 2;
    private int frame = 1;

    private static readonly (int X, int Y)[] Steps = { (0, -1), (1, 0), (0, 1), (-1, 0) };

    public Monster(MonsterKind kind) : base(Load(SpriteName(kind, 2, 1)))
    {
        Kind = kind;
    }

    private static string SpriteName(MonsterKind kind, int facing, int frame) =>
        $"e_{kind.ToString().ToLower()}_{"URDL"[facing]}{frame}";

    public override void Update(World world)
    {
        if (Kind == MonsterKind.Pink) Chase(world);
        else FollowWalls(world);
    }

    private void FollowWalls(World world)
    {
        int right = (facing + 1) % 4, left = (facing + 3) % 4, back = (facing + 2) % 4;

        // red monsters keep going straight when moving sideways
        bool straightFirst = Kind == MonsterKind.Red && (facing == 1 || facing == 3);

        int[] order = straightFirst
            ? new[] { facing, right, left, back }
            : new[] { right, facing, left, back };

        foreach (int direction in order)
        {
            if (TryStep(world, direction)) return;
        }
    }

    private void Chase(World world)
    {
        var (px, py) = world.Player!.Target;

        if (X < px && TryStep(world, 1)) return;
        if (X > px && TryStep(world, 3)) return;
        if (Y < py && TryStep(world, 2)) return;
        if (Y > py) TryStep(world, 0);
    }

    private bool TryStep(World world, int direction)
    {
        int newX = X + Steps[direction].X, newY = Y + Steps[direction].Y;
        if (world[newX, newY] is not Empty) return false;

        world.Move(this, newX, newY);
        facing = direction;
        frame = 3 - frame;
        texture = Load(SpriteName(Kind, facing, frame));
        return true;
    }
}
