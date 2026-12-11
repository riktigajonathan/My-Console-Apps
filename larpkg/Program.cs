namespace larpkg;

internal class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Welcome to Larp Package Manager! Type \"lpg --help\" for commands\n");
        string? input = "";

        while (true)
        {
            Console.Write("> ");
            input = Console.ReadLine();

            if (!Lpg.Parse(input))
                Console.WriteLine($"\"{input}\" was not recognized as a command!\n"); 
        }
    }
}
