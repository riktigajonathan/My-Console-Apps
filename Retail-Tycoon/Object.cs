using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;

namespace Retail_Tycoon
{
    internal class Object
    {
        public Vector2 Position = Vector2.Zero;
        public List<Tile> Tiles = new();
        /// <summary>
        /// The floor in which the object currently is inside of
        /// </summary>
        public Floor? CurrentFloor = null;
        private int floorIndex = 0;

        public Object() { }

        public Object(List<Tile> tiles)
        {
            Tiles = tiles;
        }

        public void EnterBuilding(Building building, int floorIndex = 0)
        {
            if (floorIndex >= building.Floors.Count)
                floorIndex = 0;

            this.floorIndex = floorIndex;
            
            EnterFloor(building.Floors[floorIndex]);
        }

        public void ExitBuilding(Building building) 
        {
            floorIndex = 0;
            ExitFloor(); 
        }

        public void EnterFloor(Floor floor)
        {
            floor.AddObject(this);
            CurrentFloor = floor;
        }

        public void ExitFloor()
        {
            if (CurrentFloor == null) return;

            CurrentFloor.RemoveObject(this);
            CurrentFloor = null;
        }

        public void Move(Vector2 movement)
        {
            Position += movement;
        }

        public void Draw()
        {
            foreach (var tile in Tiles) 
            {
                var drawTile = tile;
                drawTile.Position += Position;
                drawTile.Z += 1 + floorIndex;

                // adjust the posittion out of the floor's wall
                if (CurrentFloor != null)
                    drawTile.Position += Vector2.One*CurrentFloor.WallThickness;

                Screen.Tiles.Add(drawTile);
            }
        }
    }
}
