using System;
using KluJam.Content;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KluJam.Puzzle
{
    public class TileView : MonoBehaviour
    {
        /*
        public Button button;
        public Image background, pipe, icon, highlight, hub;
        public Image barNorth, barEast, barSouth, barWest;
        public TMP_Text label;

        public GridCoord coord;
        Board board;
        TileData data;
        GameContent content;
        Action<GridCoord> onClick;
        bool lit;

        public bool Rotatable => data != null && data.rotatable;
        public RectTransform Rect => (RectTransform)transform;

        void Awake() => button.onClick.AddListener(() => onClick?.Invoke(coord));

        public void Bind(Board b, GridCoord c, GameContent gc, Action<GridCoord> click)
        {
            board = b;
            coord = c;
            data = b[c];
            content = gc;
            onClick = click;
            lit = false;
            name = "Tile " + c;

            var look = content.board;
            label.color = look.label;
            if (content.fonts.body) label.font = content.fonts.body;
            highlight.color = look.highlight;
            highlight.enabled = false;
            hub.color = barNorth.color = barEast.color = barSouth.color = barWest.color = look.pipe;
            button.interactable = data.rotatable;

            // special tiles get a bigger icon box, plain colour if there's no art yet
            bool special = data.type == TileType.Station || data.type == TileType.Source || data.type == TileType.Fabricator;
            icon.enabled = special;
            float inset = IconAnim().HasFrames ? 0.08f : 0.22f;
            icon.rectTransform.anchorMin = new Vector2(inset, inset);
            icon.rectTransform.anchorMax = new Vector2(1 - inset, 1 - inset);
            label.text = special && !IconAnim().HasFrames ? Label() : data.type == TileType.Blocked ? "X" : "";

            Refresh();
            Animate();
        }

        public void Refresh()
        {
            var ports = board.PortsAt(coord);
            bool isPipe = data.type == TileType.Pipe || data.type == TileType.Station;
            bool pipeArt = isPipe && PipeAnim(ports).HasFrames;

            pipe.enabled = pipeArt;
            if (pipeArt) pipe.rectTransform.localEulerAngles = new Vector3(0, 0, -90f * TurnsFromNorth(ports));

            bool bars = !pipeArt;
            barNorth.enabled = bars && ports.Has(Direction.North);
            barEast.enabled = bars && ports.Has(Direction.East);
            barSouth.enabled = bars && ports.Has(Direction.South);
            barWest.enabled = bars && ports.Has(Direction.West);
            hub.enabled = bars && data.type == TileType.Pipe;
            Animate();
        }

        public void SetLit(bool on)
        {
            lit = on;
            Animate();
        }

        public void SetHighlight(bool on) => highlight.enabled = on;

        public void SetCellSize(float cell) => label.fontSize = Mathf.Max(8, Mathf.Round(cell * 0.3f));

        void Update() => Animate();

        void Animate()
        {
            if (data == null) return;
            float t = Time.time;
            var look = content.board;

            var bgAnim = data.type == TileType.Empty ? look.tileEmpty : data.type == TileType.Blocked ? look.tileBlocked : look.tileBase;
            if (bgAnim.HasFrames)
            {
                background.sprite = bgAnim.At(t);
                background.color = Color.white;
            }
            else
            {
                background.sprite = null;
                background.color = data.type == TileType.Empty ? look.empty
                    : data.type == TileType.Blocked ? look.blocked
                    : data.rotatable ? look.tile : look.fixedTile;
            }

            if (pipe.enabled) pipe.sprite = PipeAnim(board.PortsAt(coord)).At(t);

            if (icon.enabled)
            {
                var anim = IconAnim();
                icon.sprite = anim.At(t);
                icon.color = anim.HasFrames ? Color.white : IconColor();
                icon.preserveAspect = true;
            }
        }

        SpriteAnim PipeAnim(PortMask ports) => ports.IsStraight() ? content.board.pipeStraight : content.board.pipeCorner;

        SpriteAnim IconAnim()
        {
            switch (data.type)
            {
                case TileType.Source: return content.art.source;
                case TileType.Fabricator: return lit && content.art.fabricatorLit.HasFrames ? content.art.fabricatorLit : content.art.fabricator;
                case TileType.Station: return content.FindMaterial(data.material)?.sprite ?? new SpriteAnim();
                default: return new SpriteAnim();
            }
        }

        Color IconColor()
        {
            
            if (data.type == TileType.Source) return UI.PlaceholderPalette.Amber;
            if (data.type == TileType.Fabricator) return UI.PlaceholderPalette.Ember;
            var m = content.FindMaterial(data.material);
            return m != null ? m.color : Color.white;
            
        }

        string Label()
        {
            
            if (data.type == TileType.Source) return "IN";
            if (data.type == TileType.Fabricator) return "FAB";
            var m = content.FindMaterial(data.material);
            return m != null && !string.IsNullOrEmpty(m.shortLabel) ? m.shortLabel : data.material.ToString().Substring(0, 3).ToUpper();
            
        }

        static int TurnsFromNorth(PortMask p)
        {
            if (p.IsStraight()) return p.Has(Direction.North) ? 0 : 1;
            if (p == (PortMask.North | PortMask.East)) return 0;
            if (p == (PortMask.East | PortMask.South)) return 1;
            if (p == (PortMask.South | PortMask.West)) return 2;
            return 3;
        }
        */
    }
}
