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

        public int id = 0;
        public static int count = 0;

        public Object() => Init();

        public Object(Tile tile)
        {
            Tiles.Add(tile);
            Init();
        }

        public Object(List<Tile> tiles)
        {
            Tiles = tiles;
            Init();
        }

        private void Init()
        {
            // give every tile a unique id
            id = count;
            count++;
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

        public bool Move(Vector2 movement)
        {
            Vector2 oldPosition = Position;
            Position += movement;

            if (CurrentFloor != null && IsTouchingObject(CurrentFloor.Objects) || IsOutsideFloorBounds()) 
            {
                Position = oldPosition;
                return false;
            }

            return true;
        }
        
        private bool IsOutsideFloorBounds() 
        {
            if (CurrentFloor == null) return false;
            
            foreach (var tile in Tiles) 
            {
                Vector2 pos = tile.Position + Position;
                if (pos.X < 0 || pos.Y < 0 || pos.X >= CurrentFloor.Size.X-CurrentFloor.WallThickness || pos.Y >= CurrentFloor.Size.Y-CurrentFloor.WallThickness)
                    return true;
            }
            return false;
        }

        public bool IsTouchingObject(List<Object> objects)
        {
            if (CurrentFloor == null) return false;

            foreach (Object obj in objects)
            {
                if (obj.id != id && IsTouchingObject(obj))
                    return true;
            }
            return false;
        }

        public bool IsTouchingObject(Object obj)
        {
            if (obj.id == id || CurrentFloor == null) return false;

            foreach (Tile tile in Tiles)
            {
                Vector2 tilePosition = tile.Position + Position;

                foreach (Tile targetTile in obj.Tiles)
                {
                    Vector2 targetPosition = targetTile.Position + obj.Position;

                    if (tilePosition == targetPosition)
                        return true;
                }
            }

            return false;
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
