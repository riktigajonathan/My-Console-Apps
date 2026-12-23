namespace boulder_dash_plus;

class World
{
    public Tile[,] Map = {};
    public Player? Player { get; set; }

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

    public Tile this[int x, int y] =>
        x >= 0 && x < Width && y >= 0 && y < Height ? Map[x, y] : new Brick();

    public void Set(Tile tile, int x, int y)
    {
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
        Set(new Empty(), tile.X, tile.Y);
        Set(tile, tile.X+direction.x, tile.Y+direction.y);
    }

    public void Tick()
    {
        var tiles = new List<Tile>();
        for (int y = Height - 1; y >= 0; y--)
        {
            for (int x = 0; x < Width; x++)
            {
                tiles.Add(Map[x, y]);
            }
        }

        foreach (Tile tile in tiles)
        {
            if (Player!.IsDead) return;

            if (Map[tile.X, tile.Y] == tile)
                tile.Update(this);
        }
    }

    public void Draw()
    {
        foreach (Tile tile in Map)
            tile.Draw();
    }
}