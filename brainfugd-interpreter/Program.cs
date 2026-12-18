namespace brainfugd_interpreter;

class Program
{
    static void Main(string[] args)
    {
        bool showOutput = true;

        if (args.Length > 1 && args[1] == "--no-output")
        {
          showOutput = false;
        }

        if (args.Length == 0)
        {
          if (showOutput)
            Console.WriteLine("please include the path as an argument");
          return;
        }

        string code = "";

        try
        {
          code = File.ReadAllText(args[0]);
        }
        catch (Exception e)
        {
          if (showOutput) 
          {
            Console.WriteLine(e.Message);
            System.Console.WriteLine("\n...trying to run argument as a program\n");
          }
        }

        if (!(@"+-><[].,".Any(code.Contains))) 
        {
          code = args[0];
        }

        BrainfugdInterpreter bf = new();
        bf.Run(code);

        if (showOutput)
          System.Console.WriteLine("\n\nthe program executed!");
    }
}
