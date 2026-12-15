namespace brainfugd_interpreter;

class Program
{
    static void Main(string[] args)
    {
        BrainfugdInterpreter bf = new();
        bf.Run(">++++++++[<+++++++++>-]<.>++++[<+++++++>-]<+.+++++++..+++.>>++++++[<+++++++>-]<++.------------.>++++++[<+++++++++>-]<+.<.+++.------.--------.>>>++++[<++++++++>-]<+.");
    }
}
