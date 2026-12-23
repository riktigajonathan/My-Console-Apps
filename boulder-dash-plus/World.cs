namespace boulder_dash_plus;

class World
{
    public Tile[,] Map = {};
    public Player? Player { get; set; }

    public int Diamonds;
    public int DiamondsRequired;
    public int[] Keys = new int[3]; // white, red, green
    public bool LevelComplete;
    public bool QuotaJustReached;

    // monsters move in the order they are found at load: column by column
    private readonly List<Monster> green = new();
    private readonly List<Monster> red = new();
    private readonly List<Monster> purple = new();
    private readonly List<Spark> sparks = new();
    private bool purpleTurn = true;

    public static T? FindTile<T>(Tile[,] Map) where T : Tile
    {
        foreach (Tile tile in Map)
        {
            if (tile is T match) return match;
        }

        return null;
    }
    
    public int Width => Map.GetLength(0);
    public int Height => Map.GetLength(1);

    public bool Inside(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;

    public Tile this[int x, int y] =>
        Inside(x, y) ? Map[x, y] : new Brick();

    public void Set(Tile tile, int x, int y)
    {
        if (!Inside(x, y)) return;

        tile.X = x;
        tile.Y = y;
        Map[x, y] = tile;
    }

    public void Move(Tile tile, int x, int y)
    {
        Set(new Empty(), tile.X, tile.Y);
        Set(tile, x, y);
    }
    public void Move(Tile tile, (int x, int y) direction)
    {
        Move(tile, tile.X+direction.x, tile.Y+direction.y);
    }

    public void FindMonsters()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (Map[x, y] is not Monster monster) continue;

                if (monster.Kind == MonsterKind.Green) green.Add(monster);
                else if (monster.Kind == MonsterKind.Red) red.Add(monster);
                else purple.Add(monster);
            }
        }
    }

    // one game step, in the same order as the original
    public void Tick()
    {
        AgeSparks();

        Player!.Act(this);
        if (LevelComplete) return;

        MovePurple();
        Physics();
        MoveMonsters(green);
        MoveMonsters(red);

        if (!Player.IsDead) Player.Commit(this);
    }

    public void MovePurple()
    {
        if (purpleTurn) MoveMonsters(purple);
        purpleTurn = !purpleTurn;
    }

    public void MoveGreenAndRed()
    {
        MoveMonsters(green);
        MoveMonsters(red);
    }

    private void MoveMonsters(List<Monster> monsters)
    {
        foreach (Monster monster in monsters)
        {
            if (monster.IsDead || Map[monster.X, monster.Y] != monster) continue;

            monster.Update(this);
        }
    }

    // bottom row first, left to right, on the live map
    public void Physics()
    {
        for (int y = Height - 1; y >= 0; y--)
        {
            for (int x = 0; x < Width - 1; x++)
            {
                Tile tile = Map[x, y];

                if (tile is FallingTile falling)
                {
                    // a bomb blast ends the physics pass
                    if (falling.Fall(this)) return;
                }
                else if (tile == Player)
                {
                    CheckMonsterContact();
                }
            }
        }
    }

    private void CheckMonsterContact()
    {
        var (x, y) = Player!.Target;

        if (this[x - 1, y] is Monster || this[x + 1, y] is Monster ||
            this[x, y - 1] is Monster || this[x, y + 1] is Monster)
        {
            KillPlayer();
        }
    }

    public void KillPlayer() => ((IKillable)Player!).Kill(this);

    // something landed on a monster or a bomb. returns true if a bomb went off
    public bool ImpactExplosion(int centerX, int centerY)
    {
        bool hasGreen = false, hasRed = false, hasBomb = false;

        foreach (var (x, y) in Area(centerX, centerY))
        {
            Tile tile = Map[x, y];

            if (tile is Brick or BrickIce) continue;
            if (tile == Player) { KillPlayer(); continue; }

            if (tile is Monster monster)
            {
                monster.IsDead = true;
                if (monster.Kind == MonsterKind.Green) hasGreen = true;
                if (monster.Kind == MonsterKind.Red) hasRed = true;
            }
            if (tile is Bomb) hasBomb = true;

            Set(new Empty(), x, y);
        }

        if (hasBomb)
        {
            foreach (var (x, y) in Area(centerX, centerY))
            {
                if (Map[x, y] is Empty) sparks.Add(new Spark(x, y));
            }
            return true;
        }

        if (!hasGreen && !hasRed) return false;

        foreach (var (x, y) in Area(centerX, centerY))
        {
            if (Map[x, y] == Player) KillPlayer();
            else if (Map[x, y] is Empty) Set(hasGreen ? new Diamond() : new Boulder(), x, y);
        }

        return false;
    }

    // a falling bomb landed
    public void BombExplosion(int centerX, int centerY)
    {
        foreach (var (x, y) in Area(centerX, centerY))
        {
            Tile tile = Map[x, y];

            if (tile == Player) KillPlayer();
            if (tile is Monster monster) monster.IsDead = true;
            if (tile is Brick or BrickIce or Exit) continue;

            Set(new Empty(), x, y);
            sparks.Add(new Spark(x, y));
        }
    }

    private IEnumerable<(int, int)> Area(int centerX, int centerY)
    {
        for (int x = centerX - 1; x <= centerX + 1; x++)
        {
            for (int y = centerY - 1; y <= centerY + 1; y++)
            {
                if (Inside(x, y)) yield return (x, y);
            }
        }
    }

    public void CollectDiamond()
    {
        Diamonds++;
        if (Diamonds == DiamondsRequired) QuotaJustReached = true;
    }

    public void AgeSparks()
    {
        foreach (Spark spark in sparks) spark.Advance();
        sparks.RemoveAll(spark => spark.Done);
    }

    // draws only the tiles inside the view
    public void Draw(int viewX, int viewY, int viewWidth, int viewHeight)
    {
        for (int x = viewX; x < viewX + viewWidth && x < Width; x++)
        {
            for (int y = viewY; y < viewY + viewHeight && y < Height; y++)
            {
                Map[x, y].Draw();
            }
        }

        foreach (Spark spark in sparks)
        {
            if (Map[spark.X, spark.Y] is Empty) spark.Draw();
        }
    }
}
