using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Retail_Tycoon
{
    internal class Boss : Person
    {
        public List<Building> OwnedBuildings = new();

        public Dictionary<ConsoleKey, Action> Keybinds = new();

        public Boss() : base() => Init();
        public Boss(List<Tile> tiles) : base(tiles) => Init();

        private void Init()
        {
            Keybinds.Add(ConsoleKey.W, () => Move(new Vector2(0, -1)));
            Keybinds.Add(ConsoleKey.A, () => Move(new Vector2(-1, 0)));
            Keybinds.Add(ConsoleKey.S, () => Move(new Vector2(0, 1)));
            Keybinds.Add(ConsoleKey.D, () => Move(new Vector2(1, 0)));
        }

        public void ProcessInput(ConsoleKey pressedKey)
        {
            if (Keybinds.ContainsKey(pressedKey))
                Keybinds[pressedKey].Invoke();
        }
    }
}
