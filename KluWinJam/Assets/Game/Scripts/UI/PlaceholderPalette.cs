using KluJam.Crafting;
using UnityEngine;

namespace KluJam.UI
{
    // Default colours. The real values live in UiSkin / GameContent, these only seed them.
    public static class PlaceholderPalette
    {
        public static readonly Color32 Navy = new Color32(0x18, 0x28, 0x3F, 0xFF);
        public static readonly Color32 NavyDeep = new Color32(0x0F, 0x1A, 0x2B, 0xFF);
        public static readonly Color32 NavyPanel = new Color32(0x23, 0x37, 0x56, 0xFF);
        public static readonly Color32 NavyCell = new Color32(0x2C, 0x44, 0x66, 0xFF);
        public static readonly Color32 Space = new Color32(0x0A, 0x10, 0x1E, 0xFF);
        public static readonly Color32 Cream = new Color32(0xF5, 0xE6, 0xC8, 0xFF);
        public static readonly Color32 CreamMuted = new Color32(0xC9, 0xB9, 0x9A, 0xFF);
        public static readonly Color32 Teal = new Color32(0x61, 0x9C, 0x98, 0xFF);
        public static readonly Color32 TealDark = new Color32(0x3F, 0x6E, 0x6B, 0xFF);
        public static readonly Color32 Sage = new Color32(0xA5, 0xBD, 0x89, 0xFF);
        public static readonly Color32 Amber = new Color32(0xE9, 0xB6, 0x60, 0xFF);
        public static readonly Color32 Coral = new Color32(0xDC, 0x79, 0x6B, 0xFF);
        public static readonly Color32 ModalDim = new Color32(0x0F, 0x1A, 0x2B, 0xC0);

        public static readonly Color32 BoardBackground = new Color32(0xFB, 0xEB, 0xEB, 0xFF);
        public static readonly Color32 BoardEmpty = new Color32(0xF2, 0xDC, 0xDA, 0xFF);
        public static readonly Color32 BoardTile = new Color32(0xE5, 0xCB, 0xC6, 0xFF);
        public static readonly Color32 BoardFixed = new Color32(0xD3, 0xB5, 0xAC, 0xFF);
        public static readonly Color32 BoardBlocked = new Color32(0x9C, 0x85, 0x80, 0xFF);
        public static readonly Color32 TrackConnected = new Color32(0x2F, 0x7C, 0x76, 0xFF);

        public static readonly Color32 AlienMagenta = new Color32(0xE0, 0x20, 0x98, 0xFF);
        public static readonly Color32 ShipIce = new Color32(0xA0, 0xE0, 0xF8, 0xFF);
        public static readonly Color32 Ember = new Color32(0xC8, 0x58, 0x20, 0xFF);

        public static Color32 ForMaterial(MaterialId m)
        {
            switch (m)
            {
                case MaterialId.Plastic: return Amber;
                case MaterialId.Foam: return Cream;
                case MaterialId.Fabric: return Sage;
                case MaterialId.TintedGlass: return Teal;
                case MaterialId.Rubber: return new Color32(0xA0, 0x78, 0x62, 0xFF);
                default: return CreamMuted;
            }
        }
    }
}
