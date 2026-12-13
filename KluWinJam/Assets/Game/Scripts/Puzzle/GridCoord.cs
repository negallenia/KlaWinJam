using System;

namespace KluJam.Puzzle
{
    // (x = column, y = row), top-left is 0,0
    [Serializable]
    public struct GridCoord : IEquatable<GridCoord>
    {
        public int x, y;

        public GridCoord(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        //public GridCoord Step(Direction d)
        //{
            /*
            switch (d)
            {
                case Direction.North: return new GridCoord(x, y - 1);
                case Direction.East: return new GridCoord(x + 1, y);
                case Direction.South: return new GridCoord(x, y + 1);
                default: return new GridCoord(x - 1, y);
            }
            */
        //    return new GridCoord(1,1);
        //}

        public bool Equals(GridCoord o) => x == o.x && y == o.y;
        public override bool Equals(object obj) => obj is GridCoord o && Equals(o);
        public override int GetHashCode() => x * 397 ^ y;
        public static bool operator ==(GridCoord a, GridCoord b) => a.Equals(b);
        public static bool operator !=(GridCoord a, GridCoord b) => !a.Equals(b);
        public override string ToString() => x + "," + y;
    }
}
