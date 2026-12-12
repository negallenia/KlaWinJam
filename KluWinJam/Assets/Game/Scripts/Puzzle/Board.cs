using System;

namespace KluJam.Puzzle
{
    public class Board
    {
        public readonly int columns, rows;
        public readonly TileData[] tiles;
        public readonly int[] rotation;
        readonly int[] startRotation;
        public GridCoord source, fabricator;

        public Board(int columns, int rows)
        {
            this.columns = columns;
            this.rows = rows;
            tiles = new TileData[columns * rows];
            rotation = new int[columns * rows];
            startRotation = new int[columns * rows];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileData();
        }

        public int Index(GridCoord c) => c.y * columns + c.x;
        public bool Contains(GridCoord c) => c.x >= 0 && c.y >= 0 && c.x < columns && c.y < rows;
        public TileData this[GridCoord c] => tiles[Index(c)];
        public PortMask PortsAt(GridCoord c) => tiles[Index(c)].ports.Rotate(rotation[Index(c)]);

        public bool Rotate(GridCoord c)
        {
            if (!Contains(c) || !this[c].rotatable) return false;
            rotation[Index(c)] = (rotation[Index(c)] + 1) % 4;
            return true;
        }

        public void SaveStart() => Array.Copy(rotation, startRotation, rotation.Length);
        public void ResetRotations() => Array.Copy(startRotation, rotation, rotation.Length);
    }
}
