using KluJam.Crafting;

namespace KluJam.Puzzle
{
    public enum TileType_i { Empty, Blocked, Pipe, Station, Source, Fabricator }

    public class TileData_i
    {
        public TileType_i type;
        public PortMask ports; // before rotation
        public MaterialId material;
        public bool rotatable;
    }
}
