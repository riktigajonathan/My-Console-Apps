using System.Numerics;

namespace Retail_Tycoon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Screen.Init();
            
            Boss player = new Boss();
            player.Tiles.Add(new Tile(Vector2.Zero, 'O'));

            var store = new Store(new Vector2(10,2));
            player.OwnedBuildings.Add(store);

            player.EnterBuilding(store);

            while (true)
            {
                // handle input
                if (Console.KeyAvailable)
                {
                    var keyInfo = Console.ReadKey(true);

                    player.ProcessInput(keyInfo.Key);
                }

                // update
                

                // drawing
                store.DrawFloor();
                Screen.Flush();
            }
        }
    }
}
