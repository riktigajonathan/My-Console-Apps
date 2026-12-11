using System;
using System.Collections.Generic;
using System.Text;

namespace larpkg;

internal static class Lpg
{
    static string progressBarStyle = "[█]";

    public static bool Parse(string? input)
    {
        if (input == null) return false;

        if (input.StartsWith("lpg"))
        {
            string argsStr = input.Substring(3);
          
            string[] args = argsStr.Split(" ", StringSplitOptions.RemoveEmptyEntries);

            ParseLpgArguments(args);
            return true;
        }
        
        return false;
    }

    public static void ParseLpgArguments(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine(usageString);
            return;
        }

        // INSTALL COMMAND
        if (args[0].ToLower() == "install")
        {
            Console.WriteLine("i think i recognize that command from somewhere...\n");

            return;
        }

        Console.WriteLine(":(\targs not recognized: " + string.Join(" ", args) + "\n");
    }

    public static string usageString = 
@"Larp Package Manager v1.30.320
© 2026 Jonathan. All rights reserved.

The lpg command line utility enables installing applications and other packages from the command line.

usage: lpg  [<command>] [<options>]

The following commands are available:
    install
";
}
