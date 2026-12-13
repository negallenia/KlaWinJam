using System;
using System.Collections.Generic;
using KluJam.Content;
using KluJam.Crafting;
using KluJam.Puzzle;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KluJam.Core
{
    public enum GameState { Intro, Planning, Dispatching, PhaseTransition, WarpReady, Paused, Failed, Success }
    // dont forget to add visual attacks on enemy/player if adding more attacks
    public enum EnemyAttack { None, Poison, Tentacle, Lazer, Singing, Swarm, Freeze, Hit, EnergyDrain }
    public enum StationType { None, Assembler, Burner, Dispenser, Former, Input, Output, Welder }
    public enum Direction { Up, Right, Down, Left }
    public enum Items
    {
        None,
        Antidote,
        AssembledMask,
        Candle,
        Candleholder,
        Clay,      
        CopperScrap,
        Cotton,
        Cup,
        Cylinder,
        CylindersOiled,
        CylindersWelded,
        DecoyMagnet,
        Fins,
        FluffyMuffMask,
        Glass,
        HeatedSilver,
        Heatsink,
        HoneyComb,          
        IronMaskBody,
        Kaka,               
        Leather,
        Lens,               
        LiquidPlastic,
        MedBottle,
        MetalScrap,
        MetalScrapHot,      
        Mirror,
        MirrorForm,         
        MirrorFrame,
        Needle,
        OilBottle,
        Plastic,
        Plate,
        PotatoClean,
        PotatoDirty,
        Screw,
        SilverBottle,
        SilverCandleBase,
        SoftWax,
        SpaceCandleholder,
        SpaceHeater,
        SyringeBody,
        SyringeMedicine,
        SyringePusher,
        Tank,
        TankWater,
        TeaCup,             
        TeaCupHot,
        TeaLeaf,
        WaterBottle,
        WaterWithTeaLeaf,
        Wax,
        Wire
    }

    public class CraftItem
    {
        public int itemNumber;
        public int currentTileX;
        public int currentTileY;
        public Items itemType;
        public Items originalItemType;
        public GameObject Prefab;
    }

    public class GameSession : MonoBehaviour
    {
        public GameContent content;
        //public BoardController board;
        public string menuScene = "00_MainMenu";
        public int debugSeed;

        public GameState State { get; private set; }
        public RunClock Clock { get; private set; }
        public int PhaseIndex { get; private set; }
        public int CompletedPhases { get; private set; }
        public PhaseDefinition Phase => content.phases[PhaseIndex];

        public event Action<GameState> StateChanged;
        public event Action<int, PhaseDefinition> PhaseStarted;
        public event Action<int> Ticked;
        public event Action Charged;
        public event Action TimeChanged;
        public event Action<GridCoord> TileRotated;
        public event Action BoardReset;
        public event Action<int, int> WarpProgress;
        public event Action<int, MaterialId> MaterialCollected;
        public event Action<string> Feedback;

        /* Charge stuff */
        public float chargeStep;
        private float currentCharge;
        private float stepCharge;

        /* Movement */
        public float enemyStep;

        /* Attack stuff*/
        public event Action<EnemyAttack> AttackTriggered;
        public int attackDelay;
        public int projectileSpeed;
        private int attackDelayCounter;
        private EnemyAttack currentAttack;

        /* Board stuff */
        public int Rows;
        public int Columns;
        public int TileSize;
        public RectTransform Grid;
        private Board board;

        /* For crafting */
        private int inputX;
        private int inputY;
        public GameObject[] ItemPrefabs;
        public float ItemSpeed;


        public GameObject[] StationPrefabs;
        public GameObject ConveyorPrefab;

        private List<CraftItem> ItemList = new List<CraftItem>();

        GameState beforePause;
        float transitionLeft;

        //void Awake() => board.TileClicked += RequestRotation;

        void Start()
        {
            Clock = new RunClock(content.timing.totalSeconds, content.timing.tickSeconds);

            currentCharge = 0;
            stepCharge = 0;

            board = new Board(Rows, Columns);
            CreateBoardObjects(board);

            attackDelay = 5;
            attackDelayCounter = attackDelay;

            WarpProgress?.Invoke(0, content.phases.Count);
            TimeChanged?.Invoke();
            SetState(GameState.Intro);
        }

        /* Creates stantions only */
        void CreateBoardObjects(Board board)
        {
            Debug.Log($"{board}");
            for (int x = 0; x < board.columns; x++)
            {
                for (int y = 0; y < board.rows; y++)
                {
                    if (board.tiles[x, y].occupied)
                    {
                        if (board.tiles[x, y].stationType == StationType.Input)
                        {
                            inputX = x;
                            inputY = y;
                        }

                        int stationType = (int)board.tiles[x, y].stationType;
                        Debug.Log($"{this}");
                        board.tiles[x, y].stationObject = UnityEngine.Object.Instantiate(StationPrefabs[stationType], Grid);
                        Debug.Log($"{board.tiles[x, y].stationObject}");
                        board.tiles[x, y].stationObject.GetComponent<PrefabChangeScript>().Initialize(this);

                        RectTransform rect = board.tiles[x, y].stationObject.GetComponent<RectTransform>();
                        rect.anchorMin = new Vector2(0, 1);
                        rect.anchorMax = new Vector2(0, 1);
                        rect.pivot = new Vector2(0.5f, 0.5f);
                        rect.anchoredPosition = new Vector2(50 + x * TileSize, -50 - y * TileSize);

                        RectTransform childRect = rect.Find("Direction").GetComponent<RectTransform>();
                        childRect.GetComponent<PrefabChangeScript>().Initialize(this);

                        switch (board.tiles[x, y].outputDirection)
                        {
                            case Direction.Down:
                                childRect.transform.Rotate(0, 0, -90);
                                break;
                            case Direction.Left:
                                childRect.transform.Rotate(0, 0, 180);
                                break;
                            case Direction.Right:
                                // do nothing
                                break;
                            case Direction.Up:
                                childRect.transform.Rotate(0, 0, 90);
                                break;
                            default:
                                // do nothing
                                break;
                        }
                    }
                }
            }
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) TogglePause();

            float dt = Time.unscaledDeltaTime;
            if (State == GameState.Planning || State == GameState.Dispatching)
            {
                int fired = Clock.Advance(dt);
                for (int i = fired - 1; i >= 0; i--)
                {
                    Ticked?.Invoke(Clock.Ticks - i);
                    HandleGameTick();
                }

                // too slow on game tick
                if (ItemList.Count > 0)
                {
                    for (int i = 0; i < ItemList.Count; i++)
                    {
                        
                        if (ItemList[i].Prefab != null &&
                            ItemList[i].Prefab.activeSelf)
                        {
                            Debug.Log($"ItemList : {ItemList.Count} i: {i}");
                            DoItemMove(i);
                        }
                    }
                }

                TimeChanged?.Invoke();
                //if (State == GameState.Dispatching) board.TickCargo(dt);
                if (Clock.Done) SetState(GameState.Failed);
            }
            else if (State == GameState.PhaseTransition)
            {
                transitionLeft -= dt;
                if (transitionLeft <= 0)
                {
                    PhaseIndex++;
                    //LoadPhase();
                    SetState(GameState.Planning);
                }
            }
        }

        private void HandleGameTick()
        {
            currentCharge += chargeStep;
            stepCharge += chargeStep;

            if (stepCharge > 33f)
            {
                stepCharge = 0f;
                Charged?.Invoke();
            }

            // charge sound ?

            if (currentCharge > (100 + chargeStep * 3))
            {
                SetState(GameState.Success);
            }

            /* move craft items if any */
            /*
            if (ItemList.Count > 0)
            {
                for (int i = 0; i < ItemList.Count; i++)
                {
                    if (ItemList[i].Prefab != null &&
                        ItemList[i].Prefab.activeSelf)
                    {
                        DoItemMove(i);
                    }
                }
            }
            */

            /* attack trigger */
            if (currentAttack == EnemyAttack.None)
            {
                attackDelayCounter--;
                if (attackDelayCounter <= 0)
                {
                    attackDelayCounter = attackDelay;
                    currentAttack = GetRandomAttack();
                    AttackTriggered?.Invoke(currentAttack);
                    GenerateCraftItems(currentAttack);
                }
            }
        }

        public void Continue()
        {
            if (State == GameState.Intro) SetState(GameState.Planning);
        }

        public void RequestRotation(GridCoord c)
        {
            /*
            if (State != GameState.Planning || !board.Board.Rotate(c)) return;
            board.Refresh(c);
            TileRotated?.Invoke(c);
            */
        }

        public void RequestDispatch()
        {
            if (State != GameState.Planning) return;
            // For Evgeniy to figure out:
            //  - trace the route from board.Board.source following board.Board.PortsAt(...)
            //  - call CollectMaterial(slot, material) for the stations it passes (lights up the recipe slot)
            //  - SetDispatching() + board.PlayCargo(path, onArrived) if you want the cargo animation
            //  - on arrival: CompletePhase() when the recipe matches, otherwise ShowFeedback("why") + BackToPlanning()
        }

        // hooks for the route/recipe logic
        public void SetDispatching() => SetState(GameState.Dispatching);
        public void BackToPlanning() => SetState(GameState.Planning);
        public void CollectMaterial(int slot, MaterialId m) => MaterialCollected?.Invoke(slot, m);
        public void ShowFeedback(string text) => Feedback?.Invoke(text);

        public void CompletePhase()
        {
            CompletedPhases++;
            //board.SetLit(true);
            WarpProgress?.Invoke(CompletedPhases, content.phases.Count);
            if (CompletedPhases >= content.phases.Count)
            {
                SetState(GameState.WarpReady);
                return;
            }
            transitionLeft = content.timing.phaseTransitionSeconds;
            SetState(GameState.PhaseTransition);
        }

        public void ResetBoard()
        {
            /*
            if (State != GameState.Planning) return;
            board.Board.ResetRotations();
            board.RefreshAll();
            BoardReset?.Invoke();
            */
        }

        public void TogglePause()
        {
            if (State == GameState.Paused) Resume();
            else RequestPause();
        }

        public void RequestPause()
        {
            if (State != GameState.Planning && State != GameState.Dispatching && State != GameState.PhaseTransition) return;
            beforePause = State;
            SetState(GameState.Paused);
        }

        public void Resume()
        {
            if (State == GameState.Paused) SetState(beforePause);
        }

        public void RequestWarp()
        {
            if (State == GameState.WarpReady) SetState(GameState.Success);
        }

        //public void RetrySameSeed() => StartRun(0/*Seed*/);
        //public void NewRun() => StartRun(UnityEngine.Random.Range(1, int.MaxValue));
        public void GoToMenu() => SceneManager.LoadScene(menuScene);

        void SetState(GameState s)
        {
            State = s;
            //board.SetInteractable(s == GameState.Planning);
            StateChanged?.Invoke(s);
        }

        /* For outside calles (handled in bottom bar panel, for example) */
        public void FailGame()
        {
            SetState(GameState.Failed);
        }

        /* Grid click */
        public void HandleGridClick(Vector2 localPoint, bool isRightClick)
        {
            int tileX = (int)(localPoint.x / TileSize);
            int tileY = -(int)(localPoint.y / TileSize);

            Debug.Log($"Click X:{tileX} Y:{tileY}");

            if (board.tiles[tileX, tileY].occupied)
            {
                RectTransform rect = new RectTransform();
                if (board.tiles[tileX, tileY].stationType == StationType.None)
                {
                    // Conveyour
                    rect = board.tiles[tileX, tileY].stationObject.GetComponent<RectTransform>();
                }
                else
                {
                    // do not rotate output
                    if (board.tiles[tileX, tileY].stationType == StationType.Output)
                    {
                        return;
                    }
                    rect = board.tiles[tileX, tileY].stationObject.GetComponent<RectTransform>().
                    Find("Direction").GetComponent<RectTransform>();
                }

                if (isRightClick)
                {
                    rect.transform.Rotate(0, 0, -90);
                    board.tiles[tileX, tileY].outputDirection += 1;
                }
                else
                {
                    rect.transform.Rotate(0, 0, 90);
                    board.tiles[tileX, tileY].outputDirection -= 1;
                }

                if (board.tiles[tileX, tileY].outputDirection < Direction.Up)
                {
                    board.tiles[tileX, tileY].outputDirection = Direction.Left;
                }
                if (board.tiles[tileX, tileY].outputDirection > Direction.Left)
                {
                    board.tiles[tileX, tileY].outputDirection = Direction.Up;
                }
                Debug.Log($"Direction: {board.tiles[tileX, tileY].outputDirection}");
            }
            else
            {
                board.tiles[tileX, tileY].occupied = true;
                board.tiles[tileX, tileY].stationType = StationType.None;
                board.tiles[tileX, tileY].outputDirection = Direction.Right;
                board.tiles[tileX, tileY].stationObject = UnityEngine.Object.Instantiate(ConveyorPrefab, Grid);
                board.tiles[tileX, tileY].stationObject.GetComponent<PrefabChangeScript>().Initialize(this);
                RectTransform rect = board.tiles[tileX, tileY].stationObject.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0, 1);
                rect.anchorMax = new Vector2(0, 1);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2(50 + tileX * TileSize, -50 - tileY * TileSize);
            }
        }

        /* Attack stuff */
        private EnemyAttack GetRandomAttack()
        {
            return (EnemyAttack)UnityEngine.Random.Range(1, 1);
            return (EnemyAttack)UnityEngine.Random.Range(1, System.Enum.GetValues(typeof(EnemyAttack)).Length);
        }

        private void ResetEnemyAttack()
        {
            currentAttack = EnemyAttack.None;
            AttackTriggered?.Invoke(currentAttack);
        }

        private void GenerateCraftItems(EnemyAttack attack)
        {
            switch (attack)
            {
                case EnemyAttack.None:
                    ItemList.Clear();
                    break;
                case EnemyAttack.Poison:
                    ItemList.Add(new CraftItem()
                    {
                        originalItemType = Items.MetalScrap,
                        itemType = Items.MetalScrap,
                    });
                    ItemList.Add(new CraftItem()
                    {
                        originalItemType = Items.Plastic,
                        itemType = Items.Plastic,
                    });
                    ItemList.Add(new CraftItem()
                    {
                        originalItemType = Items.Plastic,
                        itemType = Items.Plastic,
                    });
                    ItemList.Add(new CraftItem()
                    {
                        originalItemType = Items.MedBottle,
                        itemType = Items.MedBottle,
                    });
                    break;
                case EnemyAttack.Tentacle:
                    ItemList.Add(new CraftItem()
                    {
                        originalItemType = Items.Clay,
                        itemType = Items.Clay,
                    });
                    ItemList.Add(new CraftItem()
                    {
                        originalItemType = Items.TeaLeaf,
                        itemType = Items.TeaLeaf,
                    });
                    ItemList.Add(new CraftItem()
                    {
                        originalItemType = Items.WaterBottle,
                        itemType = Items.Plastic,
                    });
                    break;

            }

            // Create only first item
            ItemList[0] = SetItem(ItemList[0], 0, inputX, inputY);
            /*
            if (ItemList.Count > 0)
            {
                for (int i = 0; i < ItemList.Count; i++)
                {
                    
                }
            }*/
        }

        private CraftItem SetItem(CraftItem item, int i, int x, int y)
        {
            item.currentTileX = x;
            item.currentTileY = y;
            item.itemNumber = i;
            Debug.Log($"Type: {item.itemType}");
            item.Prefab = UnityEngine.Object.Instantiate(ItemPrefabs[(int)item.itemType], Grid);
            RectTransform rect = item.Prefab.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(50 + x * TileSize, -50 - y * TileSize);
            rect.sizeDelta = new Vector2(50, 50);
            item.Prefab.SetActive(false);

            item.Prefab.SetActive(true);
            return item;
        }

        private void DestroyItem(int i)
        {
            Debug.Log($"Trying remove item {ItemList[i].itemNumber}");


            ItemList.Add(new CraftItem()
            {
                currentTileX = inputX,
                currentTileY = inputY,
                itemType = ItemList[i].originalItemType,
                originalItemType = ItemList[i].originalItemType
            });

            Destroy(ItemList[i].Prefab);
            ItemList.RemoveAt(i);

            int lastItem = ItemList.Count - 1;
            Debug.Log("OnDestroy this?");
            ItemList[lastItem] = SetItem(ItemList[lastItem], lastItem, inputX, inputY);
            return;
        }

        private void DoItemMove(int i)
        {
            if (ItemList[i].Prefab == null)
            {
                return;
            }

            // get direction
            int movingToX = ItemList[i].currentTileX;
            int movingToY = ItemList[i].currentTileY;
            Direction direction = board.tiles[ItemList[i].currentTileX, ItemList[i].currentTileY].outputDirection;
            Debug.Log($"Tile X: {movingToX} Y:{movingToY} Output: {direction}");
            switch (direction)
            {
                case Direction.Up:
                    movingToY -= 1;
                    break;
                case Direction.Down:
                    movingToY += 1;
                    break;
                case Direction.Left:
                    movingToX -= 1;
                    break;
                case Direction.Right:
                    movingToX += 1;
                    break;
                default:
                    return;
            }

            Debug.Log($"Moving to X: {movingToX} Y: {movingToY}");

            Vector2 movingToVector = new Vector2(50 + movingToX * TileSize, -50 - movingToY * TileSize);

            RectTransform rect = ItemList[i].Prefab.GetComponent<RectTransform>();
            rect.anchoredPosition = Vector2.MoveTowards(
                rect.anchoredPosition,
                movingToVector,
                ItemSpeed
            );

            // if distance more then half -> change current tile
            if (Vector2.Distance(rect.anchoredPosition, movingToVector) < 0.5f)
            {
                if (movingToX < 0 || movingToY < 0 ||
                    movingToX > Columns || movingToY > Rows ||
                    !board.tiles[movingToX, movingToY].occupied)
                {
                    Debug.Log("Destroy on out of bound");
                    DestroyItem(i);
                    return;
                }

                ItemList[i].currentTileX = movingToX;
                ItemList[i].currentTileY = movingToY;

                // recreate item if tile is empty
                

                // change item if crafting station
                if (board.tiles[movingToX, movingToY].occupied &&
                    board.tiles[movingToX, movingToY].stationType != StationType.None)
                {
                    ChangeItemType(movingToX, movingToY, i);
                }
            }

            // draw on top
            ItemList[i].Prefab.transform.SetAsLastSibling();
        }


        /* huge ass functions below*/
        // change item type in station
        private void ChangeItemType(int x, int y, int i)
        {
            // validation exit?
            StationType stationType = board.tiles[x, y].stationType;
            Items stationSlotA = board.tiles[x, y].stationSlotA;
            Items stationSlotB = board.tiles[x, y].stationSlotB;

            switch (ItemList[i].itemType)
            {
                case Items.MetalScrap:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            ItemList[i].itemType = Items.MetalScrapHot;
                            break;
                        case StationType.Former:
                            ItemList[i].itemType = Items.Kaka;
                            break;
                        case StationType.Assembler:
                            if (stationSlotA == Items.None)
                            {
                                stationSlotA = Items.MetalScrap;
                                DestroyItem(i);
                                return;
                            }
                            else
                            {
                                stationSlotB = Items.MetalScrap;
                                ItemList[i].itemType = AssembleItem(stationSlotA, stationSlotB);
                            }
                            break;
                        default:
                            break;
                    }
                    break;

                case Items.MetalScrapHot:
                    switch(stationType)
                    {
                        default:
                            break;
                    }
                    break;

                case Items.Plastic:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            ItemList[i].itemType = Items.LiquidPlastic;
                            break;
                        default:
                            return;
                    }
                    break;

                case Items.LiquidPlastic:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            break;
                        case StationType.Assembler:
                            if (stationSlotA == Items.None)
                            {
                                stationSlotA = Items.LiquidPlastic;
                                DestroyItem(i);
                                return;
                            }
                            else
                            {
                                stationSlotB = Items.LiquidPlastic;
                                ItemList[i].itemType = AssembleItem(stationSlotA, stationSlotB);
                            }
                            break;
                        default:
                            return;
                    }
                    break;

                case Items.Kaka:
                    switch (stationType)
                    {
                        case StationType.Assembler:
                        case StationType.Dispenser:
                        case StationType.Welder:
                            if (stationSlotA == Items.None)
                            {
                                stationSlotA = Items.Kaka;
                                DestroyItem(i);
                                return;
                            }
                            return;
                        default:
                            return;
                    }
                    break;

                default:
                    break;
            }

            Destroy(ItemList[i].Prefab);
            Debug.Log("Trying this?");
            SetItem(ItemList[i], i, x, y);
        }

        private Items AssembleItem(Items a, Items b)
        {
            if (a == Items.TeaLeaf || b == Items.TeaLeaf)
            {
                if (a == Items.WaterBottle || b == Items.WaterBottle)
                {
                    return Items.WaterWithTeaLeaf;
                }
            }
            return Items.Kaka;
        }

        private Items DispenseItem(Items a, Items b)
        {
            if (a == Items.SyringeBody || b == Items.SyringeBody)
            {
                if (a == Items.MedBottle || b == Items.MedBottle)
                {
                    return Items.SyringeMedicine;
                }
            }


            return Items.Kaka;
        }

        private Items WeldItem(Items a, Items b)
        {


            return Items.Kaka;
        }
    }
}
