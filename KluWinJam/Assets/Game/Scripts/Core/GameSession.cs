using System;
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

        public GameObject[] StationPrefabs;
        public GameObject ConveyorPrefab;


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
                        int stationType = (int)board.tiles[x, y].stationType;
                        Debug.Log($"{this}");
                        board.tiles[x, y].stationObject = UnityEngine.Object.Instantiate(StationPrefabs[stationType], Grid);
                        Debug.Log($"{ board.tiles[x, y].stationObject}");
                        board.tiles[x, y].stationObject.GetComponent<PrefabChangeScript>().Initialize(this);

                        RectTransform rect = board.tiles[x, y].stationObject.GetComponent<RectTransform>();
                        rect.anchorMin = new Vector2(0, 1);
                        rect.anchorMax = new Vector2(0, 1);
                        rect.pivot = new Vector2(0.5f, 0.5f);
                        rect.anchoredPosition = new Vector2(50 + x * TileSize, -50 - y * TileSize);

                        RectTransform childRect = rect.Find("Direction").GetComponent<RectTransform>();
                        childRect.GetComponent<PrefabChangeScript>().Initialize(this);

                        switch (board.tiles[x,y].outputDirection)
                        {
                            case Direction.Down:
                                childRect.transform.Rotate(0, 0, 90);
                                break;
                            case Direction.Left:
                                childRect.transform.Rotate(0, 0, 180);
                                break;
                            case Direction.Right:
                                // do nothing
                                break;
                            case Direction.Up:
                                childRect.transform.Rotate(0, 0, -90);
                                break;
                            default:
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

        public void StartRun(int seed)
        {
            
            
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

            /* attack trigger */
            if (currentAttack == EnemyAttack.None)
            {
                attackDelayCounter--;
                if (attackDelayCounter <= 0)
                {
                    attackDelayCounter = attackDelay;
                    currentAttack = GetRandomAttack();
                    AttackTriggered?.Invoke(currentAttack);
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

        public void RetrySameSeed() => StartRun(0/*Seed*/);
        public void NewRun() => StartRun(UnityEngine.Random.Range(1, int.MaxValue));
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

        /* Monster attack */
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
    }
}
