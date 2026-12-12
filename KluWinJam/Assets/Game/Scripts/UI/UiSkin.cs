using UnityEngine;

namespace KluJam.UI
{
    public enum UiRole { Panel, Screen, StatusBar, Card, Button, ButtonPrimary, Slot, Window, WarpSegment, WarpSegmentFill, DialFace }
    public enum TextRole { Heading, Body, Muted, Accent, Warning, OnPrimary, Enemy, Player }

    // for the ui, if not then flat placeholders
    [CreateAssetMenu(menuName = "KluJam/UI Skin", fileName = "UiSkin")]
    public class UiSkin : ScriptableObject
    {
        public Sprite panel, screen, statusBar, card, button, buttonPrimary, slot, window, warpSegment, warpSegmentFill, dialFace;
        public float pixelsPerUnitMultiplier = 0.25f;

        public Color panelColor = PlaceholderPalette.NavyPanel;
        public Color screenColor = PlaceholderPalette.BoardBackground;
        public Color statusBarColor = PlaceholderPalette.NavyPanel;
        public Color cardColor = PlaceholderPalette.NavyPanel;
        public Color buttonColor = PlaceholderPalette.NavyCell;
        public Color buttonPrimaryColor = PlaceholderPalette.Amber;
        public Color slotColor = PlaceholderPalette.NavyCell;
        public Color slotCollectedColor = PlaceholderPalette.Sage;
        public Color windowColor = PlaceholderPalette.Space;
        public Color warpSegmentColor = PlaceholderPalette.CreamMuted;
        public Color warpSegmentFillColor = PlaceholderPalette.Amber;
        public Color dialFaceColor = PlaceholderPalette.NavyDeep;
        public Color dialMarkColor = PlaceholderPalette.CreamMuted;
        public Color dialNeedleColor = PlaceholderPalette.Amber;
        public Color bevelLight = new Color32(0x3A, 0x55, 0x7C, 0xFF);
        public Color bevelDark = new Color32(0x0B, 0x13, 0x20, 0xFF);
        public Color glow = PlaceholderPalette.Teal;

        public Color heading = PlaceholderPalette.Cream;
        public Color body = PlaceholderPalette.Cream;
        public Color muted = PlaceholderPalette.CreamMuted;
        public Color accent = PlaceholderPalette.Amber;
        public Color warning = PlaceholderPalette.Coral;
        public Color onPrimary = PlaceholderPalette.Navy;
        public Color enemy = PlaceholderPalette.AlienMagenta;
        public Color player = PlaceholderPalette.ShipIce;

        public Sprite Get(UiRole r)
        {
            switch (r)
            {
                case UiRole.Panel: return panel;
                case UiRole.Screen: return screen;
                case UiRole.StatusBar: return statusBar;
                case UiRole.Card: return card;
                case UiRole.Button: return button;
                case UiRole.ButtonPrimary: return buttonPrimary;
                case UiRole.Slot: return slot;
                case UiRole.Window: return window;
                case UiRole.WarpSegment: return warpSegment;
                case UiRole.WarpSegmentFill: return warpSegmentFill;
                default: return dialFace;
            }
        }

        public Color ColorFor(UiRole r)
        {
            switch (r)
            {
                case UiRole.Panel: return panelColor;
                case UiRole.Screen: return screenColor;
                case UiRole.StatusBar: return statusBarColor;
                case UiRole.Card: return cardColor;
                case UiRole.Button: return buttonColor;
                case UiRole.ButtonPrimary: return buttonPrimaryColor;
                case UiRole.Slot: return slotColor;
                case UiRole.Window: return windowColor;
                case UiRole.WarpSegment: return warpSegmentColor;
                case UiRole.WarpSegmentFill: return warpSegmentFillColor;
                default: return dialFaceColor;
            }
        }

        public Color TextColor(TextRole r)
        {
            switch (r)
            {
                case TextRole.Heading: return heading;
                case TextRole.Muted: return muted;
                case TextRole.Accent: return accent;
                case TextRole.Warning: return warning;
                case TextRole.OnPrimary: return onPrimary;
                case TextRole.Enemy: return enemy;
                case TextRole.Player: return player;
                default: return body;
            }
        }

#if UNITY_EDITOR
        // so changes in the inspector show up right away in the open scene
        void OnValidate()
        {
            UnityEditor.EditorApplication.delayCall += () =>
            {
                foreach (var i in Resources.FindObjectsOfTypeAll<SkinImage>()) if (i && i.gameObject.scene.IsValid()) i.Apply();
                foreach (var t in Resources.FindObjectsOfTypeAll<SkinText>()) if (t && t.gameObject.scene.IsValid()) t.Apply();
            };
        }
#endif
    }
}
