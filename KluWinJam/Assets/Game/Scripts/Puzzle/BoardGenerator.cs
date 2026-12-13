using System;
using KluJam.Content;

namespace KluJam.Puzzle
{
    // placeholder generator  for now, random pipes + the phase's materials dropped anywhere, everything rotatable
    // For Evgeniy to figure out: real generation (lay a solution path ) and checking it
    public static class BoardGenerator
    {
        public static Board Generate(PhaseDefinition phase, int seed)
        {
            /*
            var rng = new Random(seed);
            var b = new Board(phase.columns, phase.rows);

            foreach (var t in b.tiles)
            {
                double r = rng.NextDouble();
                if (r < phase.blockedChance) t.type = TileType.Blocked;
                else if (r < phase.blockedChance + phase.pipeChance)
                {
                    t.type = TileType.Pipe;
                    t.ports = RandomPipe(rng);
                    t.rotatable = true;
                }
            }

            b.source = new GridCoord(0, phase.rows / 2);
            b.fabricator = new GridCoord(phase.columns - 1, phase.rows / 2);
            Set(b[b.source], TileType.Source, PortMask.East);
            Set(b[b.fabricator], TileType.Fabricator, PortMask.West);

            var mats = phase.stations.Count > 0 ? phase.stations : phase.recipe;
            foreach (var m in mats)
            {
                GridCoord c;
                int tries = 0;
                do c = new GridCoord(rng.Next(1, phase.columns - 1), rng.Next(phase.rows));
                while (b[c].type == TileType.Station && ++tries < 200);

                var t = b[c];
                //t.type = TileType.Station;
                t.material = m;
                t.ports = RandomPipe(rng);
                t.rotatable = true;
            }

            for (int i = 0; i < b.tiles.Length; i++)
                if (b.tiles[i].rotatable) b.rotation[i] = rng.Next(4);
            b.SaveStart();
            return b;
            */
            return null;
        }

        static void Set(TileData_i t, TileType_i type, PortMask ports)
        {
            t.type = type;
            t.ports = ports;
            t.rotatable = false;
            t.material = default;
        }

        static PortMask RandomPipe(Random rng) =>
            rng.Next(2) == 0 ? PortMask.North | PortMask.South : PortMask.North | PortMask.East;
    }
}
