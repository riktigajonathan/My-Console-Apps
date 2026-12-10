using System.Numerics;

namespace Retail_Tycoon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Screen.Init();
            
            // initialize player
            Boss player = new Boss();
            player.Tiles.Add(new Tile(Vector2.Zero, 'O'));

            // create and walk into store
            var store = new Store(new Vector2(10,5));
            player.OwnedBuildings.Add(store);
            player.EnterBuilding(store);

            // add objects to store
            store.AddObject(new Object(new Tile(
                new Vector2(5,2),
                'r'
            )));

            while (true)
            {
                // handle input
                if (Console.KeyAvailable)
                {
                    var keyInfo = Console.ReadKey(true);

                    player.ProcessInput(keyInfo.Key);
                }

                // drawing
                store.DrawFloor();
                Screen.Flush();
            }
        }
    }
}
