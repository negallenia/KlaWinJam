using System;

namespace KluJam.Puzzle
{
    public enum Direction_i { North, East, South, West }

    [Flags]
    public enum PortMask { None = 0, North = 1, East = 2, South = 4, West = 8 }

    public static class Ports
    {
        public static Direction_i Opposite(this Direction_i d) => (Direction_i)(((int)d + 2) % 4);
        public static PortMask Mask(this Direction_i d) => (PortMask)(1 << (int)d);
        public static bool Has(this PortMask m, Direction_i d) => (m & d.Mask()) != 0;
        public static bool IsStraight(this PortMask m) => m == (PortMask.North | PortMask.South) || m == (PortMask.East | PortMask.West);

        // clockwise quarter turns
        public static PortMask Rotate(this PortMask m, int turns)
        {
            int bits = (int)m;
            turns = ((turns % 4) + 4) % 4;
            return (PortMask)(((bits << turns) | (bits >> (4 - turns))) & 15);
        }
    }
}
