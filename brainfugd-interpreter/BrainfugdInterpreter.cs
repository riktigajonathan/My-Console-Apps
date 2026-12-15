public class BrainfugdInterpreter
{
    public void Run(string code)
    {
        int[] jumpMap = BuildJumpMap(code);

        byte[] memory = new byte[30_000];
        int dataPointer = 0;
        int instructionPointer = 0;

        while (instructionPointer < code.Length)
        {
            switch (code[instructionPointer])
            {
                case '>':
                    dataPointer++;
                    break;
                case '<':
                    dataPointer--;
                    break;
                case '+':
                    memory[dataPointer]++;
                    break;
                case '-':
                    memory[dataPointer]--;
                    break;
                case '.':
                    Console.Write((char)memory[dataPointer]);
                    break;
                case ',':
                    int input = Console.Read();
                    memory[dataPointer] = input == -1 ? (byte)0 : (byte)input;
                    break;
                case '[':
                    if (memory[dataPointer] == 0)
                        instructionPointer = jumpMap[instructionPointer];
                    break;
                case ']':
                    if (memory[dataPointer] != 0)
                        instructionPointer = jumpMap[instructionPointer];
                    break;
            }

            instructionPointer++;
        }
    }

    private static int[] BuildJumpMap(string code)
    {
        int[] jumpMap = new int[code.Length];
        Stack<int> unclosed = new();

        for (int i = 0; i < code.Length; i++)
        {
            switch (code[i]) 
            {
                case '[':
                    unclosed.Push(code[i]);
                    break;
                case ']':
                    int openIndex = unclosed.Pop();
                    jumpMap[openIndex] = i;
                    jumpMap[i] = openIndex;
                    break;
            }
        }

        return jumpMap;
    }
}