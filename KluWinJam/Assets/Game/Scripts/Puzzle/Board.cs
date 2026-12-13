using KluJam.Core;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace KluJam.Puzzle
{
    public struct TileData
    {
        public int tileX;
        public int tileY;
        public bool occupied;
        public StationType stationType;
        public Direction outputDirection;
        public GameObject stationObject;
        public Items stationSlotA;
        public Items stationSlotB;
    }

    public class Board
    {
        public readonly int columns, rows;
        public readonly TileData[,] tiles;

        public Board(
            int rows, 
            int columns)
        {
            //Debug.Log($"Columns:{columns} Rows:{rows}");
            this.columns = columns;
            this.rows = rows;

            /* create tiles */
            tiles = new TileData[columns, rows];
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    tiles[x, y] = new TileData
                    {
                        occupied = false,
                        stationType = StationType.None,
                        stationSlotA = Items.None,
                        stationSlotB = Items.None,
                        outputDirection = Direction.Up,
                    };
                }
            }

            /* generate set objects */
            /* output */
            int tileX, tileY;
            Direction boardSide = (Direction)UnityEngine.Random.Range(0, System.Enum.GetValues(typeof(Direction)).Length);
            Debug.Log($"Side:{boardSide}.");
            switch (boardSide)
            {
                case Direction.Up:
                    tileX = UnityEngine.Random.Range(0, columns);
                    tileY = 0;
                    break;
                case Direction.Down:
                    tileX = UnityEngine.Random.Range(0, columns);
                    tileY = rows - 1;
                    break;
                case Direction.Left:
                    tileX = 0;
                    tileY = UnityEngine.Random.Range(0, rows);
                    break;
                case Direction.Right:
                    tileX = columns - 1;
                    tileY = UnityEngine.Random.Range(0, rows);
                    break;
                default:
                    tileX = 0;
                    tileY = 0;
                    break;
            }
            Debug.Log($"Station:{StationType.Output} X:{tileX} Y:{tileY}");
            tiles[tileX, tileY].occupied = true;
            tiles[tileX, tileY].stationType = StationType.Output;
            tiles[tileX, tileY].outputDirection = boardSide;

            /* station */
            int totalStations = System.Enum.GetValues(typeof(StationType)).Length;
            for (int i = 0; i < totalStations; i++)
            {
                if ((StationType)i == StationType.None ||
                    (StationType)i == StationType.Output)
                {
                    continue;
                }
                while (true)
                {
                    tileX = UnityEngine.Random.Range(0, columns - 1);
                    tileY = UnityEngine.Random.Range(0, rows - 1);
                    if (!tiles[tileX, tileY].occupied)
                    { 
                        tiles[tileX, tileY].occupied = true;
                        tiles[tileX, tileY].stationType = (StationType)i;
                        tiles[tileX, tileY].outputDirection = (Direction)(UnityEngine.Random.Range(0, System.Enum.GetValues(typeof(Direction)).Length));
                        Debug.Log($"Station:{(StationType)i} X:{tileX} Y:{tileY}");
                        break;
                    }
                }
            }
        }
    }
}
