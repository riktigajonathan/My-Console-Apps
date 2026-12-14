using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace larpkg;

internal static class Lpg
{
    static char[] progressBarShades = ['█', '▓', '▒', '░'];
    static int progressBarLength = 48;
    static ConsoleColor[] progressBarColor = [ConsoleColor.Blue];
    static string[] loadingAnimation = ["-", "\\", "|", "/", "-", "\\", "|", "/"];
    static int animationDelay = 300;

    static ConsoleColor packageColor = ConsoleColor.Cyan;
    static ConsoleColor urlColor = ConsoleColor.Blue;
    static string larpUrl = "https://weneedmorelarping.org/larp-pkgs/";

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
        if (args.Length == 0 
            || args[0].ToLower() == "--help"
            || args[0].ToLower() == "-h"
            || args[0].ToLower() == "-?")
        {
            Console.WriteLine(usageString);
            return;
        }

        // INSTALL COMMAND
        if (args[0].ToLower() == "install")
        {
            if (args.Length < 2)
            {
                Console.WriteLine(installHelp);
                return;
            }
            string url = larpUrl+$"{args[1]}/setup.exe";
            string packageName = StringExtensions.FirstCharToUpper(args[1]);
            string packageVersion = "150.1.92.134";

            Console.Write($"Found ");
            Console.ForegroundColor = packageColor;
            Console.Write($"{packageName} ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"[");
            Console.ForegroundColor = packageColor;
            Console.Write($"Larp.{packageName}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"] Version {packageVersion}\nThis application is licensed to you by its owner.");
            Console.Write("Downloading ");
            Console.ForegroundColor = urlColor;
            Console.WriteLine(url);

            Random rng = new();

            // spinning thing phase
            int index = 0;
            var cursorPosition = Console.GetCursorPosition();
            Console.CursorVisible = false;
            for (int i = 0; i < rng.Next(2, 10); i++)
            {
                Console.SetCursorPosition(cursorPosition.Left, cursorPosition.Top);
                Console.Write(loadingAnimation[index]);
                index++;
                if (index >= loadingAnimation.Length)
                {
                    index = 0;
                }
                Thread.Sleep(animationDelay);
            }

            // progress phase
            float packageByteCount = rng.Next(500000, 10000000);
            float loadedBytes = 0f;
            float downloadSpeedMbps = 5.0f;
            float bytesPerSecond = (downloadSpeedMbps * 1_000_000f) / 8f;

            Stopwatch stopwatch = Stopwatch.StartNew();
            double lastTime = stopwatch.Elapsed.TotalSeconds;

            while (loadedBytes < packageByteCount)
            {
                double currentTime = stopwatch.Elapsed.TotalSeconds;
                float deltaTime = (float)(currentTime - lastTime);
                lastTime = currentTime;

                Console.SetCursorPosition(cursorPosition.Left, cursorPosition.Top);
                for (int i = 0; i < progressBarLength; i++) 
                {
                    float progress = loadedBytes/packageByteCount;

                    if (progress*progressBarLength > i)
                    {
                        int shadeIndex = i * progressBarShades.Length / progressBarLength;
                        Console.ForegroundColor = progressBarColor[shadeIndex];
                        Console.Write(progressBarShades[shadeIndex]);
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write(progressBarShades[0]);
                    }
                }

                loadedBytes += bytesPerSecond * deltaTime;
            }

            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.White;
            Console.CursorVisible = true;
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

    public static string installHelp =
@"Installs the selected package, either found by searching a configured source or directly from a manifest. By default, the query must case-insensitively match the id, name, or moniker of the package. Other fields can be used by passing their appropriate option. By default, install command will check package installed status and try to perform an upgrade if applicable. Override with --force to perform a direct install.

usage: lpg install [[-q] <query>...] [<options>]
";
}

// Source - https://stackoverflow.com/a/4405876
// Posted by Carlos Muñoz, modified by community. See post 'Timeline' for change history
// Retrieved 2026-12-11, License - CC BY-SA 4.0

public static class StringExtensions
{
    public static string FirstCharToUpper(this string input) =>
        input switch
        {
            null => throw new ArgumentNullException(nameof(input)),
            "" => throw new ArgumentException($"{nameof(input)} cannot be empty", nameof(input)),
            _ => string.Concat(input[0].ToString().ToUpper(), input.AsSpan(1))
        };
}
