using System;
using System.Collections.Generic;
using KluJam.Content;
using UnityEngine;
using UnityEngine.UI;

namespace KluJam.Puzzle
{
    public class BoardController : MonoBehaviour
    {
        public RectTransform viewport, gridContent, cargoLayer, cargo;
        public GridLayoutGroup grid;
        public TileView tilePrefab;
        public Image cargoImage;

        public Board Board { get; private set; }
        public event Action<GridCoord> TileClicked;

        readonly List<TileView> tiles = new List<TileView>();
        GameContent content;
        Vector2 lastSize;

        List<GridCoord> cargoPath;
        float cargoPos, cargoSpeed;
        Action cargoDone;

        public void Show(Board board, GameContent gc)
        {
            Board = board;
            content = gc;
            foreach (var t in tiles) Destroy(t.gameObject);
            tiles.Clear();

            // for (int y = 0; y < board.columns; y++)
            // for (int x = 0; x < board.rows; x++)
            //wrong
            for (int y = 0; y < board.rows; y++)
            for (int x = 0; x < board.columns; x++)
            {
                var t = Instantiate(tilePrefab, gridContent);
                //t.Bind(board, new GridCoord(x, y), gc, c => TileClicked?.Invoke(c));
                tiles.Add(t);
            }

            cargoPath = null;
            cargo.gameObject.SetActive(false);
            Layout();
        }

        public void GenerateBoard(int rows, int columns, int seed)
        {
            /*
            var rng = new Random(seed);
            var board = new Board(columns, rows);

            foreach (var tile in board.tiles)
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
            */
        }

        //public TileView TileAt(GridCoord c) => Board != null && Board.Contains(c) ? tiles[Board.Index(c)] : null;
        //public void Refresh(GridCoord c) => TileAt(c).Refresh();

        public void RefreshAll()
        {
            //foreach (var t in tiles) t.Refresh();
        }

        public void SetInteractable(bool on)
        {
            //foreach (var t in tiles) t.button.interactable = on && t.Rotatable;
        }

        //public void SetLit(bool on) => TileAt(Board.fabricator).SetLit(on);

        // Moves the cargo along a path (one tile after another). GameSession drives it via TickCargo so pause works.
        // For Evgeniy: build the path when tracing the route and pass it in here.
        public void PlayCargo(List<GridCoord> path, Action done)
        {
            cargoPath = path;
            cargoPos = 0;
            cargoDone = done;
            cargoSpeed = 1f / Mathf.Max(0.01f, content.timing.cargoSecondsPerTile);
            cargo.gameObject.SetActive(true);
        }

        public void TickCargo(float dt)
        {
            if (cargoPath == null) return;
            cargoPos = Mathf.Min(cargoPath.Count - 1, cargoPos + dt * cargoSpeed);
            int i = (int)cargoPos;
            int j = Mathf.Min(i + 1, cargoPath.Count - 1);
            cargo.anchoredPosition = Vector2.Lerp(Center(cargoPath[i]), Center(cargoPath[j]), cargoPos - i);
            if (cargoPos >= cargoPath.Count - 1)
            {
                var done = cargoDone;
                cargoPath = null;
                done?.Invoke();
            }
        }

        Vector2 Center(GridCoord c)
        {
            /*
            var rt = TileAt(c).Rect;
            Vector2 local = cargoLayer.InverseTransformPoint(rt.TransformPoint(rt.rect.center));
            return local - cargoLayer.rect.center;
            */
            return new Vector2(0,0);
        }

        void LateUpdate()
        {
            if (Board != null && viewport.rect.size != lastSize) Layout();
            if (cargo.gameObject.activeSelf)
            {
                var anim = content.art.cargo;
                cargoImage.sprite = anim.At(Time.time);
                cargoImage.color = anim.HasFrames ? Color.white : (Color)UI.PlaceholderPalette.Amber;
            }
        }

        void Layout()
        {
            lastSize = viewport.rect.size;
            var look = content.board;
            int cols = Board.columns, rows = Board.rows;
            float w = lastSize.x - look.padding * 2, h = lastSize.y - look.padding * 2;
            float cell = Mathf.Floor(Mathf.Min((w - (cols - 1) * look.gap) / cols, (h - (rows - 1) * look.gap) / rows));
            if (cell <= 0)
            {
                lastSize = Vector2.zero; // canvas not laid out yet, try again next frame
                return;
            }

            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = cols;
            grid.cellSize = new Vector2(cell, cell);
            grid.spacing = new Vector2(look.gap, look.gap);
            gridContent.sizeDelta = new Vector2(cols * cell + (cols - 1) * look.gap, rows * cell + (rows - 1) * look.gap);
            cargo.sizeDelta = Vector2.one * Mathf.Round(cell * 0.5f);
            //foreach (var t in tiles) t.SetCellSize(cell);
            LayoutRebuilder.ForceRebuildLayoutImmediate(gridContent);
        }

        private void ResetBoard()
        { 
        }
    }
}
