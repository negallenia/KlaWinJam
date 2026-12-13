using System;
using System.Collections.Generic;
using KluJam.Content;
using KluJam.Crafting;
using KluJam.Puzzle;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace KluJam.Core
{
    public enum GameState { Intro, Planning, Dispatching, PhaseTransition, WarpReady, Paused, Failed, Success }
    // dont forget to add visual attacks on enemy/player if adding more attacks
    public enum EnemyAttack { None, Poison, Tentacle, Lazer, Singing, Swarm, Freeze, Fire, EnergyDrain }
    public enum StationType { None, Assembler, Burner, Dispenser, Former, Input, Output, Welder }
    public enum Direction { Up, Right, Down, Left }
    public enum Items
    {
        None,               // 0
        Antidote,           // 1
        AssembledMask,      // 2
        Candle,             // 3
        Candleholder,       // 4
        Clay,               // 5
        CopperScrap,        // 6
        Cotton,             // 7
        Cup,                // 8
        Cylinder,           // 9
        CylindersOiled,     // 10  
        CylindersWelded,    // 11
        DecoyMagnet,        // 12
        Fins,               // 13
        FluffyMuffMask,     // 14
        Glass,              // 15
        HeatedSilver,       // 16
        Heatsink,           // 17
        HoneyComb,          // 18
        IronMaskBody,       // 19
        Kaka,               // 20
        Leather,            // 21
        Lens,               // 22
        LiquidPlastic,      // 23
        MedBottle,          // 24
        MetalScrap,         // 25
        MetalScrapHot,      // 26
        Mirror,             // 27
        MirrorForm,         // 28
        MirrorFrame,        // 29
        Needle,             // 30
        OilBottle,          // 31
        Plastic,            // 32
        Plate,              // 33
        PotatoClean,        // 34
        PotatoDirty,        // 35
        Screw,              // 36
        SilverBottle,       // 37
        SilverCandleBase,   // 38
        SoftWax,            // 39
        SpaceCandleholder,  // 40
        SpaceHeater,        // 41
        SyringeBody,        // 42
        SyringeMedicine,    // 43
        SyringePusher,      // 44
        Tank,               // 45
        TankWater,          // 46
        TeaCup,             // 47
        TeaCupHot,          // 48
        TeaLeaf,            // 49
        WaterBottle,        // 50
        WaterWithTeaLeaf,   // 51
        Wax,                // 52
        Wire                // 53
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
        public float chargeStepPerTick;
        public float currentCharge;
        public float stepCharge;
        public int minutes;
        public int pseudoMinutes;
        public int seconds;
        public int pseudoSeconds;
        public TextMeshProUGUI TimerText;
        private bool updateTimer;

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
        public int nextItemToSpawn;
        public bool canSpawn;


        public GameObject[] StationPrefabs;
        public GameObject ConveyorPrefab;

        private List<Items> ItemsToSpawn = new List<Items>();
        private List<CraftItem> ActiveItemList = new List<CraftItem>();

        GameState beforePause;
        float transitionLeft;

        //void Awake() => board.TileClicked += RequestRotation;

        void Start()
        {
            Clock = new RunClock(content.timing.totalSeconds, content.timing.tickSeconds);

            SetCountDown(minutes, seconds);

            currentCharge = 0;
            stepCharge = 0;

            attackDelay = 5;
            attackDelayCounter = attackDelay;

            WarpProgress?.Invoke(0, content.phases.Count);
            TimeChanged?.Invoke();
            SetState(GameState.Intro);
        }

        void SetCountDown(int m, int s)
        {
            int totalSeconds = s + m * 60;

            Debug.Log($"Total seconds: {totalSeconds}");
            chargeStepPerTick = 100f / totalSeconds;

            for (int i = 0; i < totalSeconds; i++)
            {
                bool loop = true;
                while(loop)
                {
                    pseudoSeconds++;

                    int ones = pseudoSeconds % 10;
                    int tens = (pseudoSeconds / 10) % 10;

                    if (pseudoSeconds >= 60)
                    {
                        pseudoMinutes++;
                        pseudoSeconds = 0;

                        int mins = pseudoMinutes % 10;
                        if (mins == 4)
                        {
                            pseudoMinutes++;
                        }
                    }

                    if (ones != 4 && tens != 4)
                    {
                        loop = false;
                    }
                }    
            }

            updateTimer = true;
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
                if (canSpawn &&
                    ItemsToSpawn.Count > 0)
                {
                    ActiveItemList.Add(new CraftItem()
                    {
                        originalItemType = ItemsToSpawn[0],
                        itemType = ItemsToSpawn[0],
                    });
                    int pointer = ActiveItemList.Count - 1;

                    // need to correct that later if time allows
                    ActiveItemList[pointer] = SetItem(ActiveItemList[pointer], pointer, inputX, inputY);

                    ItemsToSpawn.RemoveAt(0);
                    canSpawn = false;
                }

                if (ActiveItemList.Count > 0)
                {
                    for (int i = 0; i < ActiveItemList.Count; i++)
                    {
                        if (ActiveItemList[i].Prefab != null &&
                            ActiveItemList[i].Prefab.activeSelf)
                        {
                            Debug.Log($"ItemList : {ActiveItemList.Count} i: {i}");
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

            UpdateCharge();

            /* attack trigger */
            if (currentAttack == EnemyAttack.None)
            {
                attackDelayCounter--;
                if (attackDelayCounter <= 0)
                {
                    board = new Board(Rows, Columns);
                    CreateBoardObjects(board);

                    attackDelayCounter = attackDelay;
                    currentAttack = GetRandomAttack();

                    AttackTriggered?.Invoke(currentAttack);
                    GenerateCraftItems(currentAttack);
                }
            }
        }

        public void UpdateCharge()
        {
            if (updateTimer)
            {
                TimerText.text = $"Charge Time: {pseudoMinutes:D2}:{pseudoSeconds:D2}";

                bool loop = true;
                while (loop)
                {
                    pseudoSeconds--;

                    int ones = pseudoSeconds % 10;
                    int tens = (pseudoSeconds / 10) % 10;

                    if (pseudoSeconds < 0)
                    {
                        pseudoMinutes--;
                        pseudoSeconds = 59;

                        int mins = pseudoMinutes % 10;
                        if (mins == 4)
                        {
                            pseudoMinutes--;
                        }
                    }

                    if (ones != 4 && tens != 4)
                    {
                        loop = false;
                    }
                }
            }

            currentCharge += chargeStepPerTick;
            stepCharge += chargeStepPerTick;

            if (stepCharge > 33f)
            {
                stepCharge = 0f;
                Charged?.Invoke();
            }
            if (currentCharge >= 100)
            {
                updateTimer = false;
            }

            if (currentCharge > (100 + (chargeStepPerTick * 5)))
            {
                SetState(GameState.Success);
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
            //return (EnemyAttack)UnityEngine.Random.Range(1, 1);
            return (EnemyAttack)UnityEngine.Random.Range(1, System.Enum.GetValues(typeof(EnemyAttack)).Length);
        }

        private void ResetEnemyAttack()
        {
            currentAttack = EnemyAttack.None;
            AttackTriggered?.Invoke(currentAttack);
        }

        private void GenerateCraftItems(EnemyAttack attack)
        {
            canSpawn = false;
            nextItemToSpawn = 0;
            switch (attack)
            {
                case EnemyAttack.None:
                    ItemsToSpawn.Clear();
                    ActiveItemList.Clear();
                    break;
                case EnemyAttack.Poison:
                    ItemsToSpawn.Add(Items.MetalScrap);
                    ItemsToSpawn.Add(Items.Plastic);
                    ItemsToSpawn.Add(Items.Plastic);
                    ItemsToSpawn.Add(Items.MedBottle);
                    /*
                    ActiveItemList.Add(new CraftItem()
                    {
                        originalItemType = Items.MetalScrap,
                        itemType = Items.MetalScrap,
                    });
                    ActiveItemList.Add(new CraftItem()
                    {
                        originalItemType = Items.Plastic,
                        itemType = Items.Plastic,
                    });
                    ActiveItemList.Add(new CraftItem()
                    {
                        originalItemType = Items.Plastic,
                        itemType = Items.Plastic,
                    });
                    ActiveItemList.Add(new CraftItem()
                    {
                        originalItemType = Items.MedBottle,
                        itemType = Items.MedBottle,
                    });*/
                    break;
                case EnemyAttack.Tentacle:
                    ItemsToSpawn.Add(Items.Clay);
                    ItemsToSpawn.Add(Items.TeaLeaf);
                    ItemsToSpawn.Add(Items.WaterBottle);
                    break;

                case EnemyAttack.Singing:
                    ItemsToSpawn.Add(Items.MetalScrap);
                    ItemsToSpawn.Add(Items.MetalScrap);
                    ItemsToSpawn.Add(Items.Leather);
                    ItemsToSpawn.Add(Items.Cotton);
                    break;

                case EnemyAttack.Lazer:
                    ItemsToSpawn.Add(Items.MetalScrap);
                    ItemsToSpawn.Add(Items.MetalScrap);
                    ItemsToSpawn.Add(Items.Glass);
                    ItemsToSpawn.Add(Items.SilverBottle);
                    break;

                case EnemyAttack.Freeze:
                    ItemsToSpawn.Add(Items.MetalScrap);
                    ItemsToSpawn.Add(Items.MetalScrap);
                    ItemsToSpawn.Add(Items.OilBottle);
                    ItemsToSpawn.Add(Items.CopperScrap);
                    break;

                case EnemyAttack.Fire:
                    ItemsToSpawn.Add(Items.MetalScrap);
                    ItemsToSpawn.Add(Items.MetalScrap);
                    ItemsToSpawn.Add(Items.WaterBottle);
                    break;

                case EnemyAttack.Swarm:
                    ItemsToSpawn.Add(Items.SilverBottle);
                    ItemsToSpawn.Add(Items.SilverBottle);
                    ItemsToSpawn.Add(Items.HoneyComb);
                    break;

                case EnemyAttack.EnergyDrain:
                    ItemsToSpawn.Add(Items.MetalScrap);
                    ItemsToSpawn.Add(Items.PotatoDirty);
                    ItemsToSpawn.Add(Items.CopperScrap);
                    ItemsToSpawn.Add(Items.WaterBottle);
                    break;

                default:
                    break;
            }


            if (ItemsToSpawn.Count > 0)
            {
                canSpawn = true;
            }

            // Create only first item
            //ActiveItemList[nextItemToSpawn] = SetItem(ActiveItemList[0], 0, inputX, inputY);
            //nextItemToSpawn += 1;
            //if (nextItemToSpawn >= ActiveItemList.Count)
            //{
            //    nextItemToSpawn = 0;
            //}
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
            Debug.Log($"Trying remove item {ActiveItemList[i].itemNumber} Type: {ActiveItemList[i].originalItemType}");

            Items itemToCreate = ActiveItemList[i].originalItemType;

            Destroy(ActiveItemList[i].Prefab);
            ActiveItemList.RemoveAt(i);

            ItemsToSpawn.Add(itemToCreate);
            Debug.Log($"Items to create : {ItemsToSpawn.Count}");
            return;
        }

        private void TotalDestroy(int i)
        {
            Destroy(ActiveItemList[i].Prefab);
            ActiveItemList.RemoveAt(i);
        }

        private void DoItemMove(int i)
        {
            if (ActiveItemList[i].Prefab == null)
            {
                return;
            }

            // get direction
            int movingToX = ActiveItemList[i].currentTileX;
            int movingToY = ActiveItemList[i].currentTileY;
            Direction direction = board.tiles[ActiveItemList[i].currentTileX, ActiveItemList[i].currentTileY].outputDirection;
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

            RectTransform rect = ActiveItemList[i].Prefab.GetComponent<RectTransform>();
            rect.anchoredPosition = Vector2.MoveTowards(
                rect.anchoredPosition,
                movingToVector,
                ItemSpeed
            );

            // if distance more then half -> change current tile
            if (Vector2.Distance(rect.anchoredPosition, movingToVector) < 0.5f)
            {
                if (board.tiles[ActiveItemList[i].currentTileX, ActiveItemList[i].currentTileY].stationType == StationType.Input)
                {
                    if (ActiveItemList.Count > nextItemToSpawn)
                    {
                        canSpawn = true;
                    }
                }

                if  (board.tiles[ActiveItemList[i].currentTileX, ActiveItemList[i].currentTileY].stationType == StationType.Output &&
                    (ActiveItemList[i].itemType == Items.Antidote ||
                     ActiveItemList[i].itemType == Items.TeaCupHot ||
                     ActiveItemList[i].itemType == Items.FluffyMuffMask ||
                     ActiveItemList[i].itemType == Items.Mirror ||
                     ActiveItemList[i].itemType == Items.SpaceHeater ||
                     ActiveItemList[i].itemType == Items.Heatsink ||
                     ActiveItemList[i].itemType == Items.SpaceCandleholder ||
                     ActiveItemList[i].itemType == Items.DecoyMagnet))
                {
                    TotalDestroy(i);
                    currentAttack = EnemyAttack.None;
                    AttackTriggered?.Invoke(currentAttack);
                }

                Debug.Log($"Moving to X: {movingToX} Y: {movingToY} Columns: {Columns} Rows: {Rows}");
                if (movingToX < 0 || movingToY < 0 ||
                    movingToX >= Columns || movingToY >= Rows ||
                    !board.tiles[movingToX, movingToY].occupied)
                {
                    Debug.Log("Destroy on out of bound");
                    DestroyItem(i);
                    return;
                }

                ActiveItemList[i].currentTileX = movingToX;
                ActiveItemList[i].currentTileY = movingToY;

                // change item if crafting station
                if (board.tiles[movingToX, movingToY].occupied &&
                    board.tiles[movingToX, movingToY].stationType != StationType.None)
                {
                    ChangeItemType(movingToX, movingToY, i);
                }
            }

            // draw on top
            ActiveItemList[i].Prefab.transform.SetAsLastSibling();
        }


        /* huge ass functions below*/
        // change item type in station
        private void ChangeItemType(int x, int y, int i)
        {
            // validation exit: nothing is crafted at Input / Output
            StationType stationType = board.tiles[x, y].stationType;
            if (stationType == StationType.Input || stationType == StationType.Output)
            {
                return;
            }

            switch (ActiveItemList[i].itemType)
            {
                // final items 
                case Items.Antidote:
                case Items.TeaCupHot:
                case Items.DecoyMagnet:
                case Items.FluffyMuffMask:
                case Items.SpaceHeater:
                case Items.SpaceCandleholder:
                case Items.Mirror:
                case Items.Heatsink:
                case Items.HoneyComb:
                    ActiveItemList[i].itemType = Items.Kaka;
                    break;

                // Assembler 
                case Items.Candle:
                case Items.CylindersOiled:
                case Items.IronMaskBody:
                case Items.Leather:
                case Items.Lens:
                case Items.MirrorFrame:
                case Items.Needle:
                case Items.Plate:
                case Items.PotatoClean:
                case Items.Screw:
                case Items.SilverCandleBase:
                case Items.SyringeMedicine:
                case Items.SyringePusher:
                case Items.TeaLeaf:
                case Items.Wire:
                    switch (stationType)
                    {
                        case StationType.Assembler:
                            if (!UseStation(x, y, i)) return;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                // Dispenser 
                case Items.AssembledMask:
                case Items.Cotton:
                case Items.CylindersWelded:
                case Items.MedBottle:
                case Items.MirrorForm:
                case Items.OilBottle:
                case Items.PotatoDirty:
                case Items.SyringeBody:
                case Items.Tank:
                case Items.WaterWithTeaLeaf:
                    switch (stationType)
                    {
                        case StationType.Dispenser:
                            if (!UseStation(x, y, i)) return;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                // Welder 
                case Items.Cylinder:
                case Items.Fins:
                case Items.TankWater:
                    switch (stationType)
                    {
                        case StationType.Welder:
                            if (!UseStation(x, y, i)) return;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.WaterBottle:
                    switch (stationType)
                    {
                        case StationType.Assembler:
                        case StationType.Dispenser:
                            if (!UseStation(x, y, i)) return;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                // Burner / Former 
                case Items.MetalScrap:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            ActiveItemList[i].itemType = Items.MetalScrapHot;
                            break;
                        case StationType.Welder:
                            if (!UseStation(x, y, i)) return;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.CopperScrap:
                case Items.Glass:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            ActiveItemList[i].itemType = Items.MetalScrapHot;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.MetalScrapHot:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            return;
                        case StationType.Former:
                            switch (currentAttack)
                            {
                                // public enum EnemyAttack { None, Poison, Tentacle, Lazer, Singing, Swarm, Freeze, Fire, EnergyDrain }
                                case EnemyAttack.Poison:
                                    ActiveItemList[i].itemType = FormNext(x, y, Items.Needle);
                                    break;
                                case EnemyAttack.Tentacle:
                                    ActiveItemList[i].itemType = FormNext(x, y, Items.TeaCupHot);
                                    break;
                                case EnemyAttack.Lazer:
                                    ActiveItemList[i].itemType = FormNext(x, y, Items.Screw, Items.MirrorFrame, Items.Lens);
                                    break;
                                case EnemyAttack.Singing:
                                    ActiveItemList[i].itemType = FormNext(x, y, Items.Screw);
                                    break;
                                case EnemyAttack.Swarm:
                                    ActiveItemList[i].itemType = FormNext(x, y, Items.SpaceCandleholder);
                                    break;
                                case EnemyAttack.Freeze:
                                    ActiveItemList[i].itemType = FormNext(x, y, Items.Cylinder, Items.Wire);
                                    break;
                                case EnemyAttack.Fire:
                                    ActiveItemList[i].itemType = FormNext(x, y, Items.Tank, Items.Fins);
                                    break;
                                case EnemyAttack.EnergyDrain:
                                    ActiveItemList[i].itemType = FormNext(x, y, Items.Screw, Items.Wire);
                                    break;
                                default:
                                    ActiveItemList[i].itemType = Items.Kaka;
                                    break;
                            }
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.Plastic:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            ActiveItemList[i].itemType = Items.LiquidPlastic;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.LiquidPlastic:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            return;
                        case StationType.Former:
                            switch (currentAttack)
                            {
                                case EnemyAttack.Poison:
                                    ActiveItemList[i].itemType = FormNext(x, y, Items.SyringeBody, Items.SyringePusher);
                                    break;
                                default:
                                    ActiveItemList[i].itemType = Items.Kaka;
                                    break;
                            }
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.Wax:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            ActiveItemList[i].itemType = Items.SoftWax;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.SoftWax:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            return;
                        case StationType.Former:
                            ActiveItemList[i].itemType = Items.Candle;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.SilverBottle:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            ActiveItemList[i].itemType = Items.HeatedSilver;
                            break;
                        case StationType.Dispenser:
                            if (!UseStation(x, y, i)) return;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.HeatedSilver:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            return;
                        case StationType.Former:
                            switch (currentAttack)
                            {
                                case EnemyAttack.Swarm:
                                    ActiveItemList[i].itemType = FormNext(x, y, Items.Plate, Items.SilverCandleBase);
                                    break;
                                default:
                                    ActiveItemList[i].itemType = Items.Kaka;
                                    break;
                            }
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.Clay:
                    switch (stationType)
                    {
                        case StationType.Former:
                            ActiveItemList[i].itemType = Items.Cup;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.Cup:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            return;
                        case StationType.Dispenser:
                            if (!UseStation(x, y, i)) return;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.TeaCup:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            ActiveItemList[i].itemType = Items.TeaCupHot;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.Candleholder:
                    switch (stationType)
                    {
                        case StationType.Burner:
                            ActiveItemList[i].itemType = Items.SpaceCandleholder;
                            break;
                        default:
                            ActiveItemList[i].itemType = Items.Kaka;
                            break;
                    }
                    break;

                case Items.Kaka:
                    return;

                default:
                    return;
            }

            //Items itemType = ActiveItemList[i].itemType;
            Destroy(ActiveItemList[i].Prefab);
            //item.Prefab = UnityEngine.Object.Instantiate(ItemPrefabs[(int)item.itemType], Grid);
            //ActiveItemList[i].originalItemType = itemType;
            ActiveItemList[i] = SetItem(ActiveItemList[i], i, x, y);
        }

        private Items FormNext(int x, int y, params Items[] parts)
        {
            int next = Array.IndexOf(parts, board.tiles[x, y].stationSlotA) + 1;
            if (next >= parts.Length)
            {
                next = 0;
            }
            board.tiles[x, y].stationSlotA = parts[next];
            return parts[next];
        }

        private bool UseStation(int x, int y, int i)
        {
            StationType stationType = board.tiles[x, y].stationType;
            Items stationSlotA = board.tiles[x, y].stationSlotA;
            Items stationSlotB = board.tiles[x, y].stationSlotB;
            Items arrived = ActiveItemList[i].itemType;
            Items result = Items.Kaka;

            switch (stationType)
            {
                case StationType.Assembler:
                    result = AssembleItem(stationSlotA, stationSlotB, arrived);
                    break;
                case StationType.Dispenser:
                    result = DispenseItem(stationSlotA, stationSlotB, arrived);
                    break;
                case StationType.Welder:
                    result = WeldItem(stationSlotA, stationSlotB, arrived);
                    break;
            }

            if (result == Items.None)
            {
                if (stationSlotA == Items.None)
                {
                    board.tiles[x, y].stationSlotA = arrived;
                }
                else
                {
                    board.tiles[x, y].stationSlotB = arrived;
                }
                DestroyItem(i);
                return false;
            }

            board.tiles[x, y].stationSlotA = Items.None;
            board.tiles[x, y].stationSlotB = Items.None;
            ActiveItemList[i].itemType = result;
            return true;
        }

        private Items AssembleItem(Items a, Items b, Items c)
        {
            int total = CountItems(a, b, c);
            bool waiting = false;

            // Water with tea leaf: TeaLeaf + WaterBottle
            if (OnlyFrom(a, b, c, Items.TeaLeaf, Items.WaterBottle, Items.None))
            {
                if (total == 2)
                {
                    return Items.WaterWithTeaLeaf;
                }
                waiting = true;
            }

            // Antidote: SyringeMedicine + SyringePusher + Needle
            if (OnlyFrom(a, b, c, Items.SyringeMedicine, Items.SyringePusher, Items.Needle))
            {
                if (total == 3)
                {
                    return Items.Antidote;
                }
                waiting = true;
            }

            // Assembled mask: IronMaskBody + Screw + Leather
            if (OnlyFrom(a, b, c, Items.IronMaskBody, Items.Screw, Items.Leather))
            {
                if (total == 3)
                {
                    return Items.AssembledMask;
                }
                waiting = true;
            }

            // Assembled mirror: Screw + MirrorFrame + Lens
            if (OnlyFrom(a, b, c, Items.Screw, Items.MirrorFrame, Items.Lens))
            {
                if (total == 3)
                {
                    return Items.MirrorForm;
                }
                waiting = true;
            }

            // Decoy magnet: Screw + Wire + PotatoClean
            if (OnlyFrom(a, b, c, Items.Screw, Items.Wire, Items.PotatoClean))
            {
                if (total == 3)
                {
                    return Items.DecoyMagnet;
                }
                waiting = true;
            }

            // Space heater: CylindersOiled + Wire
            if (OnlyFrom(a, b, c, Items.CylindersOiled, Items.Wire, Items.None))
            {
                if (total == 2)
                {
                    return Items.SpaceHeater;
                }
                waiting = true;
            }

            // Unlit candle in candleholder: Plate + Candle + SilverCandleBase
            if (OnlyFrom(a, b, c, Items.Plate, Items.Candle, Items.SilverCandleBase))
            {
                if (total == 3)
                {
                    return Items.Candleholder;
                }
                waiting = true;
            }

            if (waiting)
            {
                return Items.None;
            }
            return Items.Kaka;
        }

        private Items DispenseItem(Items a, Items b, Items c)
        {
            int total = CountItems(a, b, c);
            bool waiting = false;

            // Syringe with medicine: SyringeBody + MedBottle
            if (OnlyFrom(a, b, c, Items.SyringeBody, Items.MedBottle, Items.None))
            {
                if (total == 2)
                {
                    return Items.SyringeMedicine;
                }
                waiting = true;
            }

            // Fluffy muff mask: AssembledMask + Cotton
            if (OnlyFrom(a, b, c, Items.AssembledMask, Items.Cotton, Items.None))
            {
                if (total == 2)
                {
                    return Items.FluffyMuffMask;
                }
                waiting = true;
            }

            // Mirror: MirrorForm + SilverBottle
            if (OnlyFrom(a, b, c, Items.MirrorForm, Items.SilverBottle, Items.None))
            {
                if (total == 2)
                {
                    return Items.Mirror;
                }
                waiting = true;
            }

            // Washed potato: PotatoDirty + WaterBottle
            if (OnlyFrom(a, b, c, Items.PotatoDirty, Items.WaterBottle, Items.None))
            {
                if (total == 2)
                {
                    return Items.PotatoClean;
                }
                waiting = true;
            }

            // Tank with water: Tank + WaterBottle
            if (OnlyFrom(a, b, c, Items.Tank, Items.WaterBottle, Items.None))
            {
                if (total == 2)
                {
                    return Items.TankWater;
                }
                waiting = true;
            }

            // Heater body with oil: CylindersWelded + OilBottle
            if (OnlyFrom(a, b, c, Items.CylindersWelded, Items.OilBottle, Items.None))
            {
                if (total == 2)
                {
                    return Items.CylindersOiled;
                }
                waiting = true;
            }

            // Tea in cup: Cup + WaterWithTeaLeaf
            if (OnlyFrom(a, b, c, Items.Cup, Items.WaterWithTeaLeaf, Items.None))
            {
                if (total == 2)
                {
                    return Items.TeaCup;
                }
                waiting = true;
            }

            if (waiting)
            {
                return Items.None;
            }
            return Items.Kaka;
        }

        private Items WeldItem(Items a, Items b, Items c)
        {
            int total = CountItems(a, b, c);
            bool waiting = false;

            // Iron mask body: MetalScrap + MetalScrap
            if (CountItem(Items.MetalScrap, a, b, c) == total)
            {
                if (total == 2)
                {
                    return Items.IronMaskBody;
                }
                if (total == 1)
                {
                    waiting = true;
                }
            }

            // Heater body: Cylinder
            if (OnlyFrom(a, b, c, Items.Cylinder, Items.None, Items.None))
            {
                if (total == 1)
                {
                    return Items.CylindersWelded;
                }
            }

            // Heatsink: TankWater + Fins
            if (OnlyFrom(a, b, c, Items.TankWater, Items.Fins, Items.None))
            {
                if (total == 2)
                {
                    return Items.Heatsink;
                }
                waiting = true;
            }

            if (waiting)
            {
                return Items.None;
            }
            return Items.Kaka;
        }

        private int CountItem(Items item, Items a, Items b, Items c)
        {
            int count = 0;
            if (a == item) count++;
            if (b == item) count++;
            if (c == item) count++;
            return count;
        }

        private int CountItems(Items a, Items b, Items c)
        {
            int count = 0;
            if (a != Items.None) count++;
            if (b != Items.None) count++;
            if (c != Items.None) count++;
            return count;
        }

        // true if every item present (not None) is one of r1, r2, r3 and appears only once
        private bool OnlyFrom(Items a, Items b, Items c, Items r1, Items r2, Items r3)
        {
            Items[] present = { a, b, c };
            foreach (Items item in present)
            {
                if (item == Items.None)
                {
                    continue;
                }
                if (item != r1 && item != r2 && item != r3)
                {
                    return false;
                }
                if (CountItem(item, a, b, c) > 1)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
