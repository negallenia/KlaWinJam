using System.Collections.Generic;
using KluJam.Crafting;
using KluJam.UI;

namespace KluJam.Content
{
    // Starting values for a new GameContent asset. After that, edit the asset.
    public static class DefaultContent
    {
        public static List<PhaseDefinition> CreatePhases() => new List<PhaseDefinition>
        {
            Phase("I", 13, 7, new[] { MaterialId.Plastic, MaterialId.Foam, MaterialId.Fabric }, MaterialId.Rubber, MaterialId.TintedGlass),
            Phase("II", 15, 8, new[] { MaterialId.Plastic, MaterialId.TintedGlass, MaterialId.Rubber }, MaterialId.Foam, MaterialId.Fabric),
            Phase("III", 17, 9, new[] { MaterialId.Fabric, MaterialId.Foam, MaterialId.Rubber }, MaterialId.TintedGlass, MaterialId.Plastic, MaterialId.Rubber),
        };

        static PhaseDefinition Phase(string n, int columns, int rows, MaterialId[] recipe, params MaterialId[] decoys)
        {
            var stations = new List<MaterialId>(recipe);
            stations.AddRange(decoys);
            return new PhaseDefinition
            {
                actLabel = "ACT " + n,
                title = "[Act " + n + " title]",
                threat = "[Threat " + n + "]",
                countermeasure = "[Countermeasure " + n + "]",
                transmission = "[Transmission " + n + "]",
                recipe = new List<MaterialId>(recipe),
                stations = stations,
                columns = columns,
                rows = rows,
            };
        }

        public static List<MaterialDefinition> CreateMaterials() => new List<MaterialDefinition>
        {
            Mat(MaterialId.Plastic, "Plastic", "PLAS"),
            Mat(MaterialId.Foam, "Foam", "FOAM"),
            Mat(MaterialId.Fabric, "Fabric", "FABR"),
            Mat(MaterialId.TintedGlass, "Tinted glass", "GLAS"),
            Mat(MaterialId.Rubber, "Rubber", "RUBR"),
        };

        static MaterialDefinition Mat(MaterialId id, string name, string label) =>
            new MaterialDefinition { id = id, displayName = name, shortLabel = label, color = PlaceholderPalette.ForMaterial(id) };
    }
}
