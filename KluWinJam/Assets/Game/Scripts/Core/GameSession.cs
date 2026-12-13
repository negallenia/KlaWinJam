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
    // ItemPrefabs[] is indexed by (int)Items - keep the prefab array in exactly this order.
    // Sources: ingredients/*.png and battle_items/*.png (None and Kaka are special).
    public enum Items
    {
        None,

        // battle items (final results)
        Antidote,
        DecoyMagnet,
        FluffyMuffMask,
        Heatsink,
        Mirror,
        SpaceCandleholder,
        SpaceHeater,
        TeaCupHot,

        // raw materials (spawned at Input)
        Clay,
        CopperScrap,
        Cotton,
        Glass,
        Leather,
        MedBottle,
        MetalScrap,
        OilBottle,
        Plastic,
        PotatoDirty,
        SilverBottle,
        TeaLeaf,
        WaterBottle,
        Wax,

        // intermediates
        AssembledMask,
        Candle,
        Candleholder,
        ClayCup,            // unfired cup (Former from Clay). No sprite yet.
        Cup,
        Cylinder,
        CylindersOiled,
        CylindersWelded,
        Fins,
        HeatedSilver,
        HoneyComb,          // has a sprite, not used by any recipe yet
        IronMaskBody,
        Lens,               // "glass pane"
        LiquidPlastic,
        MetalScrapHot,      // heated scrap; also used for heated copper and heated glass
        MirrorForm,         // "assembled mirror"
        MirrorFrame,
        Needle,
        Plate,
        PotatoClean,
        Screw,
        SilverCandleBase,
        SoftWax,
        SyringeBody,
        SyringeMedicine,
        SyringePusher,
        Tank,
        TankWater,
        TeaCup,             // tea in cup
        WaterWithTeaLeaf,
        Wire,

        // wrong combination result
        Kaka
    }

    public class CraftItem
    {
        public int itemNumber;
        public int currentTileX;
        public int currentTileY;
        public Items itemType;
        public Items originalItemType;
        // Part the Former makes from this item; assigned by the current attack's recipe
        public Items formTarget = Items.None;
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
            // backwards: stations can remove the current item from the list
            for (int i = ItemList.Count - 1; i >= 0; i--)
            {
                if (ItemList[i].Prefab.activeSelf)
                {
                    DoItemMove(i);
                }
            }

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
            // raw materials of the matching recipe (recipe_diagrams/*_images.drawio);
            // the second argument is the part the Former makes from that item
            switch (attack)
            {
                case EnemyAttack.None:
                    ItemList.Clear();
                    break;
                case EnemyAttack.Poison: // Antidote
                    AddRawItem(Items.Plastic, Items.SyringeBody);
                    AddRawItem(Items.Plastic, Items.SyringePusher);
                    AddRawItem(Items.MedBottle);
                    AddRawItem(Items.MetalScrap, Items.Needle);
                    break;
                case EnemyAttack.Tentacle: // Hot tea
                    AddRawItem(Items.Clay);
                    AddRawItem(Items.TeaLeaf);
                    AddRawItem(Items.WaterBottle);
                    break;
                case EnemyAttack.Lazer: // Mirror
                    AddRawItem(Items.MetalScrap, Items.Screw);
                    AddRawItem(Items.MetalScrap, Items.MirrorFrame);
                    AddRawItem(Items.Glass);
                    AddRawItem(Items.SilverBottle);
                    break;
                case EnemyAttack.Singing: // Fluffy muff mask
                    AddRawItem(Items.MetalScrap);
                    AddRawItem(Items.MetalScrap);
                    AddRawItem(Items.MetalScrap, Items.Screw);
                    AddRawItem(Items.Leather);
                    AddRawItem(Items.Cotton);
                    break;
                case EnemyAttack.Swarm: // Giant candle on silver candleholder
                    AddRawItem(Items.Wax);
                    AddRawItem(Items.SilverBottle, Items.Plate);
                    AddRawItem(Items.SilverBottle, Items.SilverCandleBase);
                    break;
                case EnemyAttack.Freeze: // Space heater
                    AddRawItem(Items.MetalScrap, Items.Cylinder);
                    AddRawItem(Items.OilBottle);
                    AddRawItem(Items.CopperScrap);
                    break;
                case EnemyAttack.Hit: // Heatsink
                    AddRawItem(Items.MetalScrap, Items.Tank);
                    AddRawItem(Items.MetalScrap, Items.Fins);
                    AddRawItem(Items.WaterBottle);
                    break;
                case EnemyAttack.EnergyDrain: // Decoy magnet
                    AddRawItem(Items.MetalScrap, Items.Screw);
                    AddRawItem(Items.CopperScrap);
                    AddRawItem(Items.PotatoDirty);
                    AddRawItem(Items.WaterBottle);
                    break;
            }
            if (ItemList.Count > 0)
            {
                for (int i = 0; i < ItemList.Count; i++)
                {
                    ItemList[i] = SetItem(ItemList[i], i, inputX, inputY);
                }
            }
        }

        private void AddRawItem(Items type, Items formTarget = Items.None)
        {
            ItemList.Add(new CraftItem()
            {
                originalItemType = type,
                itemType = type,
                formTarget = formTarget
            });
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

        // item is lost: put a fresh copy of the original back at Input
        private void DestroyItem(int i)
        {
            Debug.Log($"Trying remove item {ItemList[i].itemNumber}");

            ItemList.Add(new CraftItem()
            {
                currentTileX = inputX,
                currentTileY = inputY,
                itemType = ItemList[i].originalItemType,
                originalItemType = ItemList[i].originalItemType,
                formTarget = ItemList[i].formTarget
            });

            Destroy(ItemList[i].Prefab);
            ItemList.RemoveAt(i);

            int lastItem = ItemList.Count - 1;
            ItemList[lastItem] = SetItem(ItemList[lastItem], lastItem, inputX, inputY);
            return;
        }

        // item was consumed by a station (waiting in its slots): remove it without respawning
        private void AbsorbItem(int i)
        {
            Destroy(ItemList[i].Prefab);
            ItemList.RemoveAt(i);
        }

        private void DoItemMove(int i)
        {
            if (ItemList[i].Prefab == null)
            {
                return;
            }

            // recreate item if tile is empty
            if (ItemList[i].currentTileX < 0 || ItemList[i].currentTileY < 0 ||
                ItemList[i].currentTileX > Columns || ItemList[i].currentTileY > Rows ||
                !board.tiles[ItemList[i].currentTileX, ItemList[i].currentTileY].occupied)
            {
                DestroyItem(i);
                /*Debug.Log($"Trying remove item {ItemList[i].itemNumber}");

                ItemList.Add(new CraftItem()
                {
                    currentTileX = inputX,
                    currentTileY = inputY,
                    itemType = ItemList[i].originalItemType
                });

                Destroy(ItemList[i].Prefab);
                ItemList.RemoveAt(i);

                int lastItem = ItemList.Count - 1;
                ItemList[lastItem] = SetItem(ItemList[lastItem], lastItem, inputX, inputY);
                return;*/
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
                ItemList[i].currentTileX = movingToX;
                ItemList[i].currentTileY = movingToY;

                // change item if crafting station
                if (board.tiles[movingToX, movingToY].occupied &&
                    board.tiles[movingToX, movingToY].stationType != StationType.None)
                {
                    if (!ChangeItemType(movingToX, movingToY, i))
                    {
                        // item was absorbed by the station
                        return;
                    }
                }
            }

            // draw on top
            ItemList[i].Prefab.transform.SetAsLastSibling();
        }


        /* ---------- Station behavior ---------- */

        private enum CraftOutcome { Waiting, Crafted, Failed }

        private sealed class StationRecipe
        {
            public readonly Items[] inputs;
            public readonly Items output;

            public StationRecipe(Items output, params Items[] inputs)
            {
                this.output = output;
                this.inputs = inputs;
            }
        }

        // Input order does not matter. Anything not listed here is a wrong combination -> Kaka.
        private static readonly StationRecipe[] AssemblerRecipes =
        {
            new StationRecipe(Items.WaterWithTeaLeaf, Items.TeaLeaf, Items.WaterBottle),
            new StationRecipe(Items.Antidote, Items.SyringeMedicine, Items.SyringePusher, Items.Needle),
            new StationRecipe(Items.AssembledMask, Items.IronMaskBody, Items.Screw, Items.Leather),
            new StationRecipe(Items.MirrorForm, Items.Screw, Items.MirrorFrame, Items.Lens),
            new StationRecipe(Items.DecoyMagnet, Items.Screw, Items.Wire, Items.PotatoClean),
            new StationRecipe(Items.SpaceHeater, Items.CylindersOiled, Items.Wire),
            new StationRecipe(Items.Candleholder, Items.Plate, Items.Candle, Items.SilverCandleBase),
        };

        private static readonly StationRecipe[] DispenserRecipes =
        {
            new StationRecipe(Items.SyringeMedicine, Items.SyringeBody, Items.MedBottle),
            new StationRecipe(Items.FluffyMuffMask, Items.AssembledMask, Items.Cotton),
            new StationRecipe(Items.Mirror, Items.MirrorForm, Items.SilverBottle),
            new StationRecipe(Items.PotatoClean, Items.PotatoDirty, Items.WaterBottle),
            new StationRecipe(Items.TankWater, Items.Tank, Items.WaterBottle),
            new StationRecipe(Items.CylindersOiled, Items.CylindersWelded, Items.OilBottle),
            new StationRecipe(Items.TeaCup, Items.Cup, Items.WaterWithTeaLeaf),
        };

        private static readonly StationRecipe[] WelderRecipes =
        {
            new StationRecipe(Items.IronMaskBody, Items.MetalScrap, Items.MetalScrap),
            new StationRecipe(Items.CylindersWelded, Items.Cylinder),
            new StationRecipe(Items.Heatsink, Items.TankWater, Items.Fins),
        };

        // Called when an item arrives at a station tile.
        // Burner/Former change the item. Assembler/Dispenser/Welder collect items in the tile slots
        // (A, B) until a recipe is complete (2 or 3 inputs), then the arriving item becomes the result.
        // Wrong combination -> Kaka. Nothing arriving -> nothing happens (no output).
        // Returns false if the item was consumed (removed from ItemList).
        private bool ChangeItemType(int x, int y, int i)
        {
            CraftItem item = ItemList[i];
            Items result;

            switch (board.tiles[x, y].stationType)
            {
                case StationType.Burner:
                    result = BurnItem(item);
                    break;

                case StationType.Former:
                    result = FormItem(item);
                    break;

                case StationType.Assembler:
                case StationType.Dispenser:
                case StationType.Welder:
                    if (!TryCraft(x, y, item.itemType, out result))
                    {
                        // still waiting for the other inputs: item stays in the slots
                        AbsorbItem(i);
                        return false;
                    }
                    break;

                default:
                    // Input, Output
                    return true;
            }

            if (result == item.itemType)
            {
                return true;
            }

            item.itemType = result;
            Destroy(item.Prefab);
            SetItem(item, i, x, y);
            return true;
        }

        // Returns true when the station produced an item (recipe done or wrong combination).
        private bool TryCraft(int x, int y, Items arrived, out Items result)
        {
            StationType stationType = board.tiles[x, y].stationType;
            List<Items> inputs = new List<Items>();
            if (board.tiles[x, y].stationSlotA != Items.None) inputs.Add(board.tiles[x, y].stationSlotA);
            if (board.tiles[x, y].stationSlotB != Items.None) inputs.Add(board.tiles[x, y].stationSlotB);
            inputs.Add(arrived);

            CraftOutcome outcome;
            switch (stationType)
            {
                case StationType.Assembler:
                    outcome = AssembleItem(inputs, out result);
                    break;
                case StationType.Dispenser:
                    outcome = DispenseItem(inputs, out result);
                    break;
                default:
                    outcome = WeldItem(inputs, out result);
                    break;
            }

            Debug.Log($"{stationType} at X:{x} Y:{y}: [{string.Join(", ", inputs)}] -> {outcome} {(outcome == CraftOutcome.Waiting ? "" : result.ToString())}");

            if (outcome == CraftOutcome.Waiting)
            {
                // a waiting buffer is always shorter than the longest recipe (3), so 2 slots are enough
                board.tiles[x, y].stationSlotA = inputs[0];
                board.tiles[x, y].stationSlotB = inputs.Count > 1 ? inputs[1] : Items.None;
                return false;
            }

            board.tiles[x, y].stationSlotA = Items.None;
            board.tiles[x, y].stationSlotB = Items.None;
            return true;
        }

        private Items BurnItem(CraftItem item)
        {
            switch (item.itemType)
            {
                case Items.MetalScrap:
                case Items.CopperScrap:
                case Items.Glass:
                    return Items.MetalScrapHot; // the Former tells them apart by originalItemType
                case Items.Plastic:
                    return Items.LiquidPlastic;
                case Items.Wax:
                    return Items.SoftWax;
                case Items.SilverBottle:
                    return Items.HeatedSilver;
                case Items.ClayCup:
                    return Items.Cup;
                case Items.TeaCup:
                    return Items.TeaCupHot;
                case Items.Candleholder:
                    return Items.SpaceCandleholder;

                // already processed by a burner: stays as it is
                case Items.MetalScrapHot:
                case Items.LiquidPlastic:
                case Items.SoftWax:
                case Items.HeatedSilver:
                case Items.Cup:
                case Items.TeaCupHot:
                case Items.SpaceCandleholder:
                case Items.Kaka:
                    return item.itemType;

                default:
                    return Items.Kaka;
            }
        }

        private Items FormItem(CraftItem item)
        {
            switch (item.itemType)
            {
                case Items.MetalScrapHot:
                    switch (item.originalItemType)
                    {
                        case Items.CopperScrap:
                            return Items.Wire;
                        case Items.Glass:
                            return Items.Lens;
                        default:
                            return PickFormTarget(item, Items.Screw, Items.Needle, Items.Fins,
                                Items.Tank, Items.Cylinder, Items.MirrorFrame);
                    }
                case Items.LiquidPlastic:
                    return PickFormTarget(item, Items.SyringeBody, Items.SyringePusher);
                case Items.HeatedSilver:
                    return PickFormTarget(item, Items.Plate, Items.SilverCandleBase);
                case Items.SoftWax:
                    return Items.Candle;
                case Items.Clay:
                    return Items.ClayCup;
                default:
                    return Items.Kaka;
            }
        }

        // The attack decides what the Former makes; a missing/unsuitable target is a wrong form -> Kaka
        private static Items PickFormTarget(CraftItem item, params Items[] allowed)
        {
            return Array.IndexOf(allowed, item.formTarget) >= 0 ? item.formTarget : Items.Kaka;
        }

        private CraftOutcome AssembleItem(List<Items> inputs, out Items output)
        {
            return ResolveRecipe(AssemblerRecipes, inputs, out output);
        }

        private CraftOutcome DispenseItem(List<Items> inputs, out Items output)
        {
            return ResolveRecipe(DispenserRecipes, inputs, out output);
        }

        private CraftOutcome WeldItem(List<Items> inputs, out Items output)
        {
            return ResolveRecipe(WelderRecipes, inputs, out output);
        }

        // Crafted: inputs match a recipe exactly.
        // Waiting: inputs are only a part of some recipe.
        // Failed:  inputs fit no recipe -> output is Kaka.
        private static CraftOutcome ResolveRecipe(StationRecipe[] recipes, List<Items> inputs, out Items output)
        {
            output = Items.Kaka;
            bool partial = false;

            foreach (StationRecipe recipe in recipes)
            {
                if (inputs.Count > recipe.inputs.Length || !IsPartOf(inputs, recipe.inputs))
                {
                    continue;
                }

                if (inputs.Count == recipe.inputs.Length)
                {
                    output = recipe.output;
                    return CraftOutcome.Crafted;
                }
                partial = true;
            }

            return partial ? CraftOutcome.Waiting : CraftOutcome.Failed;
        }

        // every input is used at most as many times as the recipe has it
        private static bool IsPartOf(List<Items> inputs, Items[] recipeInputs)
        {
            List<Items> remaining = new List<Items>(recipeInputs);
            foreach (Items input in inputs)
            {
                if (!remaining.Remove(input))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
