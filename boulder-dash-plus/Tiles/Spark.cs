namespace boulder_dash_plus;

class Spark : Tile
{
    private int age;

    public Spark(int x, int y) : base(Load("bomb2"))
    {
        X = x;
        Y = y;
    }

    public bool Done => age >= 2;

    public void Advance()
    {
        age++;
        texture = Load("bomb3");
    }
}