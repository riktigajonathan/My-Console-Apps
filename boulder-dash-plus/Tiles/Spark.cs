namespace boulder_dash_plus;

class Spark : Tile
{
    private int age;

    public Spark(int x, int y) : base(Load("bomb2"))
    {
        X = x;
        Y = y;
    }

    public bool Done => age >= 5;

    public void Advance()
    {
        age++;
        if (age < 5) texture = Load($"bomb{age + 2}");
    }
}