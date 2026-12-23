namespace boulder_dash_plus;

using System.Text.Json;

public record Level(int Number, int DiamondsRequired, string[] Rows);
public record LevelPack(Level[] Levels);

public static class Levels
{
    static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static LevelPack? LoadLevelPack(string path = "Assets/levels.json")
    {
        string jsonString = File.ReadAllText(path);
        LevelPack? levelPack = JsonSerializer.Deserialize<LevelPack>(jsonString, Options);
        
        System.Console.WriteLine();
        
        return levelPack;
    }
}