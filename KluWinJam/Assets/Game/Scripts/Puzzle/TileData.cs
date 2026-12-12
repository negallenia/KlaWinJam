using KluJam.Crafting;

namespace KluJam.Puzzle
{
    public enum TileType { Empty, Blocked, Pipe, Station, Source, Fabricator }

    public class TileData
    {
        public TileType type;
        public PortMask ports; // before rotation
        public MaterialId material;
        public bool rotatable;
    }
}
