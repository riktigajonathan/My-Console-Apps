using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Retail_Tycoon
{
    internal struct Tile
    {
        public Vector2 Position = Vector2.Zero;
        public int Z = 0;
        public TileVisual Visual = new();

        public Tile(Vector2 pos, TileVisual visual)
        {
            Position = pos;

            Visual = visual;
        }

        public Tile(Vector2 pos, char charVisual = '?', ConsoleColor foregroundColor = ConsoleColor.White, ConsoleColor backgroundColor = ConsoleColor.Black)
        {
            Position = pos;

            Visual = new(charVisual, foregroundColor, backgroundColor);
        }

        public void Draw()
        {
            Screen.Tiles.Add(this);
        }
    }

    struct TileVisual
    {
        public char CharVisual;
        public ConsoleColor ForegroundColor;
        public ConsoleColor BackgroundColor;

        public TileVisual(char charVisual = '?', ConsoleColor foregroundColor = ConsoleColor.White, ConsoleColor backgroundColor = ConsoleColor.Black)
        {
            CharVisual = charVisual;
            ForegroundColor = foregroundColor;
            BackgroundColor = backgroundColor;
        }
    }
}
