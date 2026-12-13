using System.Linq;
using KluJam.Content;
using KluJam.Crafting;
using KluJam.Puzzle;
using NUnit.Framework;

namespace KluJam.Tests
{
    public class BoardTests
    {
        /*
        static PhaseDefinition Phase(int cols = 13, int rows = 7) => new PhaseDefinition
        {
            columns = cols,
            rows = rows,
            recipe = { MaterialId.Plastic, MaterialId.Foam, MaterialId.Fabric },
            stations = { MaterialId.Plastic, MaterialId.Foam, MaterialId.Fabric, MaterialId.Rubber },
        };

        [Test]
        public void PortsRotateClockwise()
        {
            Assert.AreEqual(PortMask.East | PortMask.West, (PortMask.North | PortMask.South).Rotate(1));
            Assert.AreEqual(PortMask.East | PortMask.South, (PortMask.North | PortMask.East).Rotate(1));
            Assert.AreEqual(PortMask.North | PortMask.East, (PortMask.North | PortMask.East).Rotate(4));
            Assert.AreEqual(Direction.South, Direction.North.Opposite());
        }

        [Test]
        public void RotatingChangesPortsNotTheTile()
        {
            var b = new Board(5, 5);
            var c = new GridCoord(2, 2);
            b[c].type = TileType.Pipe;
            b[c].ports = PortMask.North | PortMask.East;
            b[c].rotatable = true;
            var tile = b[c];

            Assert.IsTrue(b.Rotate(c));
            Assert.AreSame(tile, b[c]);
            Assert.AreEqual(PortMask.East | PortMask.South, b.PortsAt(c));
            for (int i = 0; i < 3; i++) b.Rotate(c);
            Assert.AreEqual(PortMask.North | PortMask.East, b.PortsAt(c));
        }

        [Test]
        public void FixedTilesAndOutsideCellsDontRotate()
        {
            var b = BoardGenerator.Generate(Phase(), 1);
            Assert.IsFalse(b.Rotate(b.source));
            Assert.IsFalse(b.Rotate(b.fabricator));
            Assert.IsFalse(b.Rotate(new GridCoord(-1, 0)));
            Assert.IsFalse(b.Rotate(new GridCoord(13, 0)));
        }

        [Test]
        public void ResetGoesBackToTheStart()
        {
            var b = BoardGenerator.Generate(Phase(), 3);
            var start = b.rotation.ToArray();
            for (int i = 0; i < b.tiles.Length; i++) b.Rotate(new GridCoord(i % b.columns, i / b.columns));
            b.ResetRotations();
            CollectionAssert.AreEqual(start, b.rotation);
        }

        [TestCase(13, 7)]
        [TestCase(17, 9)]
        [TestCase(7, 9)]
        public void GeneratorUsesThePhaseSizeAndPlacesEverything(int cols, int rows)
        {
            var b = BoardGenerator.Generate(Phase(cols, rows), 42);
            Assert.AreEqual(cols, b.columns);
            Assert.AreEqual(rows, b.rows);
            Assert.AreEqual(TileType.Source, b[b.source].type);
            Assert.AreEqual(TileType.Fabricator, b[b.fabricator].type);
            Assert.AreEqual(0, b.source.x);
            Assert.AreEqual(cols - 1, b.fabricator.x);
            Assert.AreEqual(4, b.tiles.Count(t => t.type == TileType.Station));
            Assert.IsTrue(b.tiles.Where(t => t.type == TileType.Pipe || t.type == TileType.Station).All(t => t.rotatable));
        }

        [Test]
        public void SameSeedSameBoard()
        {
            var a = BoardGenerator.Generate(Phase(), 7);
            var b = BoardGenerator.Generate(Phase(), 7);
            CollectionAssert.AreEqual(a.rotation, b.rotation);
            CollectionAssert.AreEqual(a.tiles.Select(t => t.type), b.tiles.Select(t => t.type));
            CollectionAssert.AreEqual(a.tiles.Select(t => t.material), b.tiles.Select(t => t.material));
        }

        [Test]
        public void EmptyStationListFallsBackToTheRecipe()
        {
            var p = Phase();
            p.stations.Clear();
            var b = BoardGenerator.Generate(p, 5);
            Assert.AreEqual(3, b.tiles.Count(t => t.type == TileType.Station));
        }

        [Test]
        public void DefaultPhasesAreWideBoards()
        {
            var phases = DefaultContent.CreatePhases();
            Assert.AreEqual(3, phases.Count);
            Assert.AreEqual(13, phases[0].columns);
            Assert.AreEqual(17, phases[2].columns);
            Assert.IsTrue(phases.All(p => p.stations.Count > p.recipe.Count));
        }
        */
    }
}
