using System;
using System.Collections.Generic;
using System.Text;

namespace Retail_Tycoon
{
    internal static class Screen
    {
        public static List<Tile> Tiles = new();
        public static ConsoleColor BackgroundColor = ConsoleColor.Black;

        private static Dictionary<(int X, int Y), TileVisual> _previousFrame = new();
        private static readonly StringBuilder _buffer = new(4096);

        private static readonly string[] _fgAnsi =
        {
            "\x1b[30m", "\x1b[34m", "\x1b[32m", "\x1b[36m",
            "\x1b[31m", "\x1b[35m", "\x1b[33m", "\x1b[37m",
            "\x1b[90m", "\x1b[94m", "\x1b[92m", "\x1b[96m",
            "\x1b[91m", "\x1b[95m", "\x1b[93m", "\x1b[97m"
        };

        private static readonly string[] _bgAnsi =
        {
            "\x1b[40m", "\x1b[44m", "\x1b[42m", "\x1b[46m",
            "\x1b[41m", "\x1b[45m", "\x1b[43m", "\x1b[47m",
            "\x1b[100m", "\x1b[104m", "\x1b[102m", "\x1b[106m",
            "\x1b[101m", "\x1b[105m", "\x1b[103m", "\x1b[107m"
        };

        public static void Init()
        {
            Tiles = new();
            _previousFrame.Clear();
            Console.CursorVisible = false;
            Console.BackgroundColor = BackgroundColor;
            Console.Clear();
        }

        public static void Flush()
        {
            var currentFrame = new Dictionary<(int X, int Y), Tile>();
            int width = Console.WindowWidth;
            int height = Console.WindowHeight;

            foreach (var tile in Tiles)
            {
                var pos = ((int)(tile.Position.X * 2), (int)tile.Position.Y);

                if (pos.Item1 < 0 || pos.Item1 >= width ||
                    pos.Item2 < 0 || pos.Item2 >= height)
                    continue;

                if (!currentFrame.TryGetValue(pos, out var existing) || tile.Z >= existing.Z)
                {
                    currentFrame[pos] = tile;
                }
            }

            _buffer.Clear();
            ConsoleColor? lastFg = null;
            ConsoleColor? lastBg = null;

            string defaultBg = _bgAnsi[(int)BackgroundColor];
            foreach (var prevPos in _previousFrame.Keys)
            {
                if (!currentFrame.ContainsKey(prevPos))
                {
                    if (lastBg != BackgroundColor)
                    {
                        _buffer.Append(defaultBg);
                        lastBg = BackgroundColor;
                    }
                    _buffer.Append($"\x1b[{prevPos.Y + 1};{prevPos.X + 1}H  ");
                }
            }

            var nextPreviousFrame = new Dictionary<(int X, int Y), TileVisual>(currentFrame.Count);
            foreach (var kvp in currentFrame)
            {
                var pos = kvp.Key;
                var visual = kvp.Value.Visual;
                nextPreviousFrame[pos] = visual;

                if (_previousFrame.TryGetValue(pos, out var oldVisual) && oldVisual.Equals(visual))
                    continue;

                _buffer.Append($"\x1b[{pos.Y + 1};{pos.X + 1}H");

                if (lastFg != visual.ForegroundColor)
                {
                    _buffer.Append(_fgAnsi[(int)visual.ForegroundColor]);
                    lastFg = visual.ForegroundColor;
                }

                if (lastBg != visual.BackgroundColor)
                {
                    _buffer.Append(_bgAnsi[(int)visual.BackgroundColor]);
                    lastBg = visual.BackgroundColor;
                }

                _buffer.Append(visual.CharVisual);
            }

            if (_buffer.Length > 0)
            {
                Console.Write(_buffer.ToString());
            }

            _previousFrame = nextPreviousFrame;
            Tiles.Clear();
        }
    }
}