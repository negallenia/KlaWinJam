using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using KluJam.Audio;
using KluJam.Content;
using KluJam.Core;
using KluJam.Encounter;
using KluJam.Puzzle;
using KluJam.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;
using static KluJam.EditorTools.KluJamUiBuild;
using Object = UnityEngine.Object;

namespace KluJam.EditorTools
{
    [NoAutoStaticsCleanup] // editor-only build state
    public static class KluJamUiScaffold
    {
        public const string MenuScenePath = Root + "/Scenes/00_MainMenu.unity";
        public const string GameplayScenePath = Root + "/Scenes/01_Gameplay.unity";
        public const string TilePrefabPath = Root + "/Prefabs/UI/TileView.prefab";
        public const string SlotPrefabPath = Root + "/Prefabs/UI/IngredientSlot.prefab";
        public const string SegmentPrefabPath = Root + "/Prefabs/UI/WarpSegment.prefab";

        static TMP_FontAsset heading, body;
        static UiSkin skin;

        [MenuItem("Tools/KluJam/Create Functional UI Skeleton")]
        static void CreateFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Run();
        }

        // Rebuilds the gameplay scene + UI prefabs with the current layout.
        // The old scene is copied to <project>/SceneBackups first and edited texts are carried over by object path.
        [MenuItem("Tools/KluJam/Rebuild Gameplay Scene")]
        static void RebuildFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Rebuild();
        }

        public static void CreateFromCommandLine()
        {
            Run();
            EditorApplication.Exit(0);
        }

        public static void RebuildFromCommandLine()
        {
            Rebuild();
            EditorApplication.Exit(0);
        }

        public static void Rebuild()
        {
            var texts = new Dictionary<string, string>();
            if (File.Exists(GameplayScenePath))
            {
                Directory.CreateDirectory("SceneBackups");
                File.Copy(GameplayScenePath, "SceneBackups/01_Gameplay_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".unity");
                var old = EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
                foreach (var t in old.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<TMP_Text>(true)))
                    texts[PathOf(t.transform)] = t.text;
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                AssetDatabase.DeleteAsset(GameplayScenePath);
            }

            AssetDatabase.DeleteAsset(TilePrefabPath);
            AssetDatabase.DeleteAsset(SlotPrefabPath);
            AssetDatabase.DeleteAsset(SegmentPrefabPath);
            Run();

            var scene = EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
            foreach (var t in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<TMP_Text>(true)))
                if (texts.TryGetValue(PathOf(t.transform), out var s)) t.text = s;
            EditorSceneManager.SaveScene(scene);
        }

        public static void Run()
        {
            AssetDatabase.Refresh();
            EnsureFolder(Root + "/Scenes");
            EnsureFolder(Root + "/Data");
            EnsureFolder(Root + "/Prefabs/UI");
            PixelArtImport();
            skin = Skin();

            var content = AssetDatabase.LoadAssetAtPath<GameContent>(ContentPath);
            if (!content)
            {
                content = ScriptableObject.CreateInstance<GameContent>();
                content.materials = DefaultContent.CreateMaterials();
                content.phases = DefaultContent.CreatePhases();
                AssetDatabase.CreateAsset(content, ContentPath);
            }
            FillContent(content, skin);
            AssetDatabase.SaveAssets();
            heading = content.fonts.heading;
            body = content.fonts.body;

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            MakePrefab(TilePrefabPath, TilePrefab);
            MakePrefab(SlotPrefabPath, SlotPrefab);
            MakePrefab(SegmentPrefabPath, SegmentPrefab);

            if (!File.Exists(MenuScenePath)) BuildMenu();
            if (!File.Exists(GameplayScenePath)) BuildGameplay();

            var scenes = EditorBuildSettings.scenes.Where(s => s.path != MenuScenePath && s.path != GameplayScenePath).ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(MenuScenePath, true));
            scenes.Insert(1, new EditorBuildSettingsScene(GameplayScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
        }

        static void MakePrefab(string path, Func<GameObject> build)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path)) return;
            var go = build();
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
        }

        // ---------------- prefabs

        static GameObject TilePrefab()
        {

            var root = Ui("TileView", null);
            var tile = root.AddComponent<TileView>();
            /*
            tile.background = Img(root, Color.white, true);
            tile.button = root.AddComponent<Button>();
            tile.button.targetGraphic = tile.background;
            ButtonLook(tile.button);

            tile.pipe = Part(root, "Pipe", Vector2.zero, Vector2.one);
            tile.pipe.preserveAspect = true;
            tile.barNorth = Part(root, "BarNorth", new Vector2(0.42f, 0.5f), new Vector2(0.58f, 1));
            tile.barEast = Part(root, "BarEast", new Vector2(0.5f, 0.42f), new Vector2(1, 0.58f));
            tile.barSouth = Part(root, "BarSouth", new Vector2(0.42f, 0), new Vector2(0.58f, 0.5f));
            tile.barWest = Part(root, "BarWest", new Vector2(0, 0.42f), new Vector2(0.5f, 0.58f));
            tile.hub = Part(root, "Hub", new Vector2(0.38f, 0.38f), new Vector2(0.62f, 0.62f));
            tile.icon = Part(root, "Icon", new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.9f));
            var label = Ui("Label", root.transform);
            Stretch(label);
            tile.label = label.AddComponent<TextMeshProUGUI>();
            tile.label.font = body;
            tile.label.alignment = TextAlignmentOptions.Center;
            tile.label.raycastTarget = false;
            tile.highlight = Part(root, "Highlight", Vector2.zero, Vector2.one);
            */
            return root;
        }

        static Image Part(GameObject parent, string name, Vector2 min, Vector2 max)
        {
            var go = Ui(name, parent.transform);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return Img(go, Color.white);
        }

        static GameObject SlotPrefab()
        {
            var root = Ui("IngredientSlot", null);
            ((RectTransform)root.transform).sizeDelta = new Vector2(110, 112);
            var slot = root.AddComponent<IngredientSlotView>();
            Skinned(root, skin, UiRole.Slot, true, false, false, 3);
            slot.background = root.GetComponent<Image>();
            var le = root.AddComponent<LayoutElement>();
            le.minWidth = 60;
            le.preferredWidth = 110;
            le.preferredHeight = 112;

            var icon = Ui("Icon", root.transform);
            Anchor(icon, new Vector2(0.5f, 1), new Vector2(0, -12), new Vector2(56, 56));
            slot.icon = Img(icon, Color.white);

            var name = Ui("Name", root.transform);
            var rt = (RectTransform)name.transform;
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.offsetMin = new Vector2(6, 8);
            rt.offsetMax = new Vector2(-6, 36);
            slot.nameLabel = Tmp(name, "---", body, 22, skin, TextRole.Body, TextAlignmentOptions.Center);
            slot.nameLabel.textWrappingMode = TextWrappingModes.NoWrap;
            slot.nameLabel.overflowMode = TextOverflowModes.Ellipsis;
            slot.nameLabel.enableAutoSizing = true;
            slot.nameLabel.fontSizeMin = 12;
            slot.nameLabel.fontSizeMax = 22;

            var order = Ui("Order", root.transform);
            Anchor(order, new Vector2(0, 1), new Vector2(6, -4), new Vector2(24, 22));
            slot.orderLabel = Tmp(order, "1", body, 20, skin, TextRole.Muted, TextAlignmentOptions.TopLeft);

            var check = Ui("Check", root.transform);
            Anchor(check, new Vector2(1, 1), new Vector2(-6, -4), new Vector2(34, 22));
            slot.checkLabel = Tmp(check, "OK", body, 20, skin, TextRole.OnPrimary, TextAlignmentOptions.TopRight);
            return root;
        }

        static GameObject SegmentPrefab()
        {
            var root = Ui("WarpSegment", null);
            ((RectTransform)root.transform).sizeDelta = new Vector2(150, 28);
            Skinned(root, skin, UiRole.WarpSegment, false);
            var le = root.AddComponent<LayoutElement>();
            le.preferredWidth = 150;
            le.preferredHeight = 28;
            var hollow = Ui("Hollow", root.transform);
            Stretch(hollow, 4, 4, 4, 4);
            Img(hollow, PlaceholderPalette.NavyDeep);
            var fill = Ui("Fill", root.transform);
            Stretch(fill, 7, 7, 7, 7);
            Skinned(fill, skin, UiRole.WarpSegmentFill, false);
            var seg = root.AddComponent<WarpSegmentView>();
            seg.fill = fill.GetComponent<Image>();
            seg.fill.enabled = false;
            return root;
        }

        // ---------------- scenes

        static void BuildMenu()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var content = AssetDatabase.LoadAssetAtPath<GameContent>(ContentPath);
            MakeCamera();
            MakeEventSystem();
            var safe = MakeCanvas(out _);

            var alien = Ui("AlienImage", safe);
            Place(alien, 200, 300, 360, 360);
            var alienImg = Img(alien, Color.white);
            alienImg.sprite = content.art.alien.At(0);
            alienImg.preserveAspect = true;
            var ship = Ui("ShipImage", safe);
            Anchor(ship, new Vector2(0, 1), new Vector2(1540, -500), new Vector2(320, 320), new Vector2(0.5f, 0.5f));
            var shipImg = Img(ship, Color.white);
            shipImg.sprite = content.art.ship.At(0);
            shipImg.preserveAspect = true;
            ship.transform.localEulerAngles = new Vector3(0, 0, 90);

            Label(safe, "TitleText", "GAME TITLE", heading, 76, TextRole.Heading, TextAlignmentOptions.Center, 560, 150, 800, 110);
            Label(safe, "SubtitleText", "[Slogan]", body, 32, TextRole.Muted, TextAlignmentOptions.Center, 560, 266, 800, 50);

            var menu = new GameObject("MenuController").AddComponent<MainMenuController>();
            menu.playButton = MakeButton(safe, "PlayButton", "PLAY", true, 720, 420, 480, 72);
            menu.howToPlayButton = MakeButton(safe, "HowToPlayButton", "HOW TO PLAY", false, 720, 512, 480, 64);
            menu.settingsButton = MakeButton(safe, "SettingsButton", "SETTINGS", false, 720, 596, 480, 64);
            menu.creditsButton = MakeButton(safe, "CreditsButton", "CREDITS", false, 720, 680, 480, 64);

            menu.modalRoot = Ui("ModalRoot", safe);
            Stretch(menu.modalRoot);
            Img(menu.modalRoot, PlaceholderPalette.ModalDim, true);

            menu.howToPlayPanel = Card(menu.modalRoot.transform, "HowToPlayPanel", "HOW TO PLAY", 900, 640, out var howTo);
            howTo.text = "[Story intro]\n\n1. Click tracks to rotate them.\n2. Link IN to the fabricator through the recipe stations, in order.\n"
                + "3. Press DISPATCH.\n4. Each recipe charges the warp drive.\n5. Press WARP NOW before the enemy reaches you.";
            menu.settingsPanel = Card(menu.modalRoot.transform, "SettingsPanel", "SETTINGS", 800, 520, out var settingsBody);
            settingsBody.text = "";
            menu.musicSlider = MakeSlider(menu.settingsPanel.transform, "MusicSlider", "MUSIC", 150);
            menu.sfxSlider = MakeSlider(menu.settingsPanel.transform, "SfxSlider", "EFFECTS", 240);
            menu.creditsPanel = Card(menu.modalRoot.transform, "CreditsPanel", "CREDITS", 800, 560, out var credits);
            credits.text = "[Team credits]\n\nFonts: Pixelify Sans and VT323, SIL Open Font License 1.1.\nMade for KluJam WS26.";
            menu.backButtons = new[]
            {
                CardButton(menu.howToPlayPanel.transform, "BackButton", "BACK", 0, false),
                CardButton(menu.settingsPanel.transform, "BackButton", "BACK", 0, false),
                CardButton(menu.creditsPanel.transform, "BackButton", "BACK", 0, false),
            };
            menu.modalRoot.SetActive(false);
            EditorSceneManager.SaveScene(scene, MenuScenePath);
        }

        static void BuildGameplay()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var content = AssetDatabase.LoadAssetAtPath<GameContent>(ContentPath);
            MakeCamera();
            MakeEventSystem();

            var systems = new GameObject("Systems");
            var session = Child<GameSession>(systems, "GameSession");
            var board = Child<BoardController>(systems, "BoardController");
            var audio = Child<GameAudio>(systems, "GameAudio");
            session.content = content;
            //session.board = board;
            audio.session = session;
            audio.musicSource = audio.gameObject.AddComponent<AudioSource>();
            audio.sfxSource = audio.gameObject.AddComponent<AudioSource>();
            audio.musicSource.playOnAwake = audio.sfxSource.playOnAwake = false;

            var safe = MakeCanvas(out var canvasGo);
            var hud = canvasGo.AddComponent<GameHud>();
            hud.session = session;

            // status bar
            var status = Panel(safe, "StatusBar", UiRole.StatusBar, 24, 16, 1872, 64);
            Label(status.transform, "SystemTitle", "[GAME TITLE]", heading, 30, TextRole.Heading, TextAlignmentOptions.Left, 48, 16, 560, 64, 24, 16);
            hud.phaseText = Label(status.transform, "PhaseText", "ACT I / III", heading, 30, TextRole.Accent, TextAlignmentOptions.Center, 640, 16, 300, 64, 24, 16);
            Label(status.transform, "TimeLabel", "TIME LEFT", body, 28, TextRole.Muted, TextAlignmentOptions.Right, 960, 16, 190, 64, 24, 16);
            hud.dial = Dial(status.transform, 1166, 20, 56);
            hud.timeText = Label(status.transform, "TimeText", "05:00", body, 46, TextRole.Heading, TextAlignmentOptions.Left, 1238, 16, 200, 64, 24, 16);
            hud.pauseButton = MakeButton(status.transform, "PauseButton", "PAUSE", false, 1712, 24, 168, 48, 24, 16);

            // board
            var boardPanel = Panel(safe, "BoardPanel", UiRole.Panel, 24, 100, 1064, 694);
            Label(boardPanel.transform, "BoardHeader", "MATERIAL ROUTING   IN > collect in order > FABRICATOR", heading, 28, TextRole.Heading,
                TextAlignmentOptions.Left, 48, 116, 1016, 46, 24, 100);
            var viewport = Ui("GridViewport", boardPanel.transform);
            Place(viewport, 48, 174, 1016, 536, 24, 100);
            Skinned(viewport, skin, UiRole.Screen, true, true, true);
            var grid = Ui("GridContent", viewport.transform);
            Anchor(grid, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100, 100));
            board.grid = grid.AddComponent<GridLayoutGroup>();
            board.gridContent = (RectTransform)grid.transform;
            board.viewport = (RectTransform)viewport.transform;
            var cargoLayer = Ui("CargoLayer", viewport.transform);
            Stretch(cargoLayer);
            board.cargoLayer = (RectTransform)cargoLayer.transform;
            var cargo = Ui("Cargo", cargoLayer.transform);
            Anchor(cargo, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(28, 28));
            board.cargo = (RectTransform)cargo.transform;
            board.cargoImage = Img(cargo, PlaceholderPalette.Amber);
            board.cargoImage.preserveAspect = true;
            cargo.SetActive(false);
            board.tilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(TilePrefabPath).GetComponent<TileView>();

            hud.resetButton = MakeButton(boardPanel.transform, "ResetButton", "RESET", false, 48, 730, 180, 48, 24, 100);
            hud.hintText = Label(boardPanel.transform, "BoardHint", "Click tracks to rotate them.", body, 28, TextRole.Muted, TextAlignmentOptions.Center, 248, 730, 576, 48, 24, 100);
            hud.dispatchButton = MakeButton(boardPanel.transform, "DispatchButton", "DISPATCH", true, 844, 730, 220, 48, 24, 100);

            // recipe side
            var recipePanel = Panel(safe, "RecipePanel", UiRole.Panel, 1108, 100, 788, 694);
            var rp = recipePanel.transform;
            const float px = 1108, py = 100;
            var recipe = recipePanel.AddComponent<RecipeView>();
            recipe.session = session;
            recipe.title = Label(rp, "PhaseTitle", "[Act title]", heading, 34, TextRole.Accent, TextAlignmentOptions.Left, 1132, 116, 740, 48, px, py);
            recipe.transmission = Label(rp, "TransmissionText", "[Transmission]", body, 28, TextRole.Body, TextAlignmentOptions.TopLeft, 1132, 176, 740, 92, px, py);
            var threatIcon = Ui("ThreatIcon", rp);
            Place(threatIcon, 1132, 280, 44, 44, px, py);
            recipe.threatIcon = Img(threatIcon, Color.white);
            recipe.threatIcon.preserveAspect = true;
            recipe.threat = Label(rp, "ThreatText", "THREAT:", body, 30, TextRole.Warning, TextAlignmentOptions.Left, 1188, 280, 684, 44, px, py);

            var gadget = Panel(rp, "GadgetCard", UiRole.Slot, 1132 - px, 336 - py, 740, 90);
            var gadgetIcon = Ui("GadgetIcon", gadget.transform);
            Place(gadgetIcon, 12, 8, 74, 74);
            recipe.gadgetIcon = Img(gadgetIcon, Color.white);
            recipe.gadgetIcon.preserveAspect = true;
            Label(gadget.transform, "GadgetHeading", "COUNTERMEASURE", body, 24, TextRole.Muted, TextAlignmentOptions.Left, 100, 8, 620, 30);
            recipe.gadgetName = Label(gadget.transform, "GadgetName", "[Countermeasure]", heading, 32, TextRole.Heading, TextAlignmentOptions.Left, 100, 40, 620, 44);

            Label(rp, "RecipeHeading", "REQUIRED RECIPE", body, 26, TextRole.Muted, TextAlignmentOptions.Left, 1132, 440, 740, 32, px, py);
            var row = Ui("RecipeSlots", rp);
            Place(row, 1132, 476, 740, 112, px, py);
            var hl = row.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = 8;
            hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = hl.childControlHeight = true;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = true;
            recipe.slotRow = (RectTransform)row.transform;
            recipe.slotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SlotPrefabPath).GetComponent<IngredientSlotView>();

            Label(rp, "WarpLabel", "WARP READINESS", body, 26, TextRole.Body, TextAlignmentOptions.Left, 1132, 604, 230, 40, px, py);
            var segments = Ui("WarpSegments", rp);
            Place(segments, 1372, 610, 500, 28, px, py);
            var sl = segments.AddComponent<HorizontalLayoutGroup>();
            sl.spacing = 12;
            sl.childControlWidth = sl.childControlHeight = true;
            sl.childForceExpandWidth = sl.childForceExpandHeight = false;
            hud.warpSegments = (RectTransform)segments.transform;
            hud.segmentPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SegmentPrefabPath).GetComponent<WarpSegmentView>();

            recipe.feedback = Label(rp, "FeedbackText", "", body, 24, TextRole.Body, TextAlignmentOptions.Left, 1132, 652, 740, 66, px, py);
            hud.warpButton = MakeButton(rp, "WarpButton", "WARP NOW", true, 1132, 730, 740, 48, px, py);
            hud.warpButton.gameObject.SetActive(false);

            // space window
            var encounterPanel = Panel(safe, "EncounterPanel", UiRole.Panel, 24, 818, 1872, 238);
            var window = Ui("SpaceWindow", encounterPanel.transform);
            Place(window, 40, 834, 1840, 206, 24, 818);
            Skinned(window, skin, UiRole.Window, true, true, true);
            var encounter = encounterPanel.AddComponent<EncounterView>();
            encounter.session = session;
            encounter.window = (RectTransform)window.transform;

            var bg = Ui("Background", window.transform);
            Stretch(bg, 4, 4, 4, 4);
            encounter.background = Img(bg, Color.white);
            encounter.background.enabled = false;
            var stars = Ui("Stars", window.transform);
            Stretch(stars, 4, 4, 4, 4);
            stars.AddComponent<RectMask2D>();
            stars.AddComponent<Starfield>().content = content;

            encounter.enemy = Actor(window.transform, "Enemy", "Enemy", TextRole.Enemy, out encounter.enemyImage);
            encounter.ship = Actor(window.transform, "Ship", "You", TextRole.Player, out encounter.shipImage);
            encounter.shipImage.transform.localEulerAngles = new Vector3(0, 0, 90); // sprite points up, turn it to face the enemy

            var statusText = Ui("StatusText", window.transform);
            var srt = (RectTransform)statusText.transform;
            srt.anchorMin = new Vector2(0, 1);
            srt.anchorMax = Vector2.one;
            srt.pivot = new Vector2(0.5f, 1);
            srt.offsetMin = new Vector2(200, -46);
            srt.offsetMax = new Vector2(-200, -8);
            encounter.status = Tmp(statusText, "[Threat]", heading, 28, skin, TextRole.Heading, TextAlignmentOptions.Center);

            // overlays last so they sit on top and block clicks
            var overlays = Ui("OverlayRoot", safe);
            Stretch(overlays);
            hud.introPanel = Modal(overlays.transform, "IntroPanel", "[INTRO TITLE]", 900, 600,
                "[Intro text]\n\nClick tracks to rotate them. Link IN to the fabricator through the recipe stations in order, then press DISPATCH.");
            hud.continueButton = CardButton(Card(hud.introPanel), "ContinueButton", "START", 0, true);

            hud.pausePanel = Modal(overlays.transform, "PausePanel", "PAUSED", 700, 520, "Game paused.");
            hud.resumeButton = CardButton(Card(hud.pausePanel), "ResumeButton", "RESUME", 2, false);
            hud.restartButton = CardButton(Card(hud.pausePanel), "RestartButton", "RESTART", 1, false);
            hud.pauseMenuButton = CardButton(Card(hud.pausePanel), "MenuButton", "MAIN MENU", 0, false);

            hud.failurePanel = Modal(overlays.transform, "FailurePanel", "CAUGHT!", 800, 560, "[Failure text]");
            hud.retryButton = CardButton(Card(hud.failurePanel), "RetrySameSeedButton", "RETRY SAME BOARDS", 2, false);
            hud.failNewRunButton = CardButton(Card(hud.failurePanel), "NewRunButton", "NEW RUN", 1, false);
            hud.failMenuButton = CardButton(Card(hud.failurePanel), "MenuButton", "MAIN MENU", 0, false);

            hud.transitionPanel = Modal(overlays.transform, "TransitionPanel", "COUNTERMEASURE CRAFTED", 800, 300, "");
            hud.transitionText = Card(hud.transitionPanel).Find("Body").GetComponent<TMP_Text>();

            hud.endingPanel = Modal(overlays.transform, "EndingPanel", "ESCAPED!", 800, 640, "[Ending text]");
            ((RectTransform)Card(hud.endingPanel).Find("Body")).sizeDelta = new Vector2(680, 180);
            hud.endingStats = Label(Card(hud.endingPanel), "ResultStats", "", body, 26, TextRole.Muted, TextAlignmentOptions.Center, 40, 300, 720, 64);
            hud.replayButton = CardButton(Card(hud.endingPanel), "ReplaySameSeedButton", "REPLAY SAME BOARDS", 2, false);
            hud.endNewRunButton = CardButton(Card(hud.endingPanel), "NewRunButton", "NEW RUN", 1, false);
            hud.endMenuButton = CardButton(Card(hud.endingPanel), "MenuButton", "MAIN MENU", 0, false);

            foreach (var p in new[] { hud.introPanel, hud.pausePanel, hud.failurePanel, hud.transitionPanel, hud.endingPanel }) p.SetActive(false);
            EditorSceneManager.SaveScene(scene, GameplayScenePath);
        }

        // ---------------- pieces

        static T Child<T>(GameObject parent, string name) where T : Component
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            return go.AddComponent<T>();
        }

        static void MakeCamera()
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.position = new Vector3(0, 0, -10);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = PlaceholderPalette.NavyDeep;
            go.AddComponent<AudioListener>();
        }

        static void MakeEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<UnityEngine.EventSystems.EventSystem>();
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>().AssignDefaultActions();
        }

        static Transform MakeCanvas(out GameObject canvasGo)
        {
            canvasGo = new GameObject("Canvas", typeof(RectTransform)) { layer = UiLayer };
            canvasGo.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var backdrop = Ui("Backdrop", canvasGo.transform);
            Stretch(backdrop);
            Img(backdrop, PlaceholderPalette.NavyDeep);
            var safe = Ui("SafeArea", canvasGo.transform);
            Anchor(safe, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920, 1080));
            safe.AddComponent<ReferenceAreaScaler>();
            var bg = Ui("Background", safe.transform);
            Stretch(bg);
            Img(bg, PlaceholderPalette.Navy);
            return safe.transform;
        }

        static GameObject Panel(Transform parent, string name, UiRole role, float x, float y, float w, float h)
        {
            var go = Ui(name, parent);
            Place(go, x, y, w, h);
            Skinned(go, skin, role);
            return go;
        }

        static TMP_Text Label(Transform parent, string name, string text, TMP_FontAsset font, float size, TextRole role, TextAlignmentOptions align,
            float x, float y, float w, float h, float px = 0, float py = 0)
        {
            var go = Ui(name, parent);
            Place(go, x, y, w, h, px, py);
            return Tmp(go, text, font, size, skin, role, align);
        }

        static Button MakeButton(Transform parent, string name, string label, bool primary, float x, float y, float w, float h, float px = 0, float py = 0)
        {
            var go = Ui(name, parent);
            Place(go, x, y, w, h, px, py);
            Skinned(go, skin, primary ? UiRole.ButtonPrimary : UiRole.Button, true, false, false, 3);
            go.GetComponent<Image>().raycastTarget = true;
            var b = go.AddComponent<Button>();
            b.targetGraphic = go.GetComponent<Image>();
            ButtonLook(b);
            var l = Ui("Label", go.transform);
            Stretch(l);
            Tmp(l, label, heading, h > 60 ? 32 : 28, skin, primary ? TextRole.OnPrimary : TextRole.Heading, TextAlignmentOptions.Center);
            return b;
        }

        static void ButtonLook(Button b)
        {
            var c = b.colors;
            c.highlightedColor = new Color(0.88f, 0.88f, 0.88f);
            c.pressedColor = new Color(0.72f, 0.72f, 0.72f);
            c.selectedColor = Color.white;
            c.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.55f);
            c.fadeDuration = 0.05f;
            b.colors = c;
            var nav = b.navigation;
            nav.mode = Navigation.Mode.None;
            b.navigation = nav;
        }

        static TimerDial Dial(Transform parent, float x, float y, float size)
        {
            var knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            var go = Ui("TimerDial", parent);
            Place(go, x, y, size, size, 24, 16);
            Img(go, Color.white);
            var face = Skinned(go, skin, UiRole.DialFace, false);
            face.fallbackSprite = knob;
            face.Apply();

            var dial = go.AddComponent<TimerDial>();
            dial.skin = skin;
            var marks = Ui("Marks", go.transform);
            Stretch(marks);
            dial.marks = (RectTransform)marks.transform;
            var needle = Ui("Needle", go.transform);
            Anchor(needle, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(4, size * 0.5f - 7), new Vector2(0.5f, 0));
            dial.needle = (RectTransform)needle.transform;
            dial.needleImage = Img(needle, skin.dialNeedleColor);
            var cap = Ui("Cap", go.transform);
            Anchor(cap, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10, 10), new Vector2(0.5f, 0.5f));
            Img(cap, skin.dialNeedleColor).sprite = knob;
            return dial;
        }

        static RectTransform Actor(Transform window, string name, string label, TextRole role, out Image image)
        {
            var go = Ui(name, window);
            Anchor(go, new Vector2(0, 0.5f), Vector2.zero, new Vector2(140, 140), new Vector2(0.5f, 0.5f));
            var img = Ui(name + "Image", go.transform);
            Stretch(img);
            image = Img(img, Color.white);
            image.preserveAspect = true;
            var l = Ui(name + "Label", go.transform);
            Anchor(l, new Vector2(0.5f, 0), new Vector2(0, -2), new Vector2(200, 26), new Vector2(0.5f, 1));
            Tmp(l, label, body, 24, skin, role, TextAlignmentOptions.Center);
            return (RectTransform)go.transform;
        }

        static Transform Card(GameObject modal) => modal.transform.Find("Card");

        static GameObject Modal(Transform parent, string name, string title, float w, float h, string text)
        {
            var root = Ui(name, parent);
            Stretch(root);
            Img(root, PlaceholderPalette.ModalDim, true);
            Card(root.transform, "Card", title, w, h, out var bodyText);
            bodyText.text = text;
            return root;
        }

        static GameObject Card(Transform parent, string name, string title, float w, float h, out TMP_Text bodyText)
        {
            var card = Ui(name, parent);
            Anchor(card, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(w, h));
            Skinned(card, skin, UiRole.Card);
            card.GetComponent<Image>().raycastTarget = true;
            Label(card.transform, "Title", title, heading, 44, TextRole.Accent, TextAlignmentOptions.Center, 40, 28, w - 80, 64);
            bodyText = Label(card.transform, "Body", "", body, 30, TextRole.Body, TextAlignmentOptions.Top, 60, 108, w - 120, Mathf.Max(80, h - 348));
            return card;
        }

        // slot 0 = bottom button
        static Button CardButton(Transform card, string name, string label, int slot, bool primary)
        {
            var size = ((RectTransform)card).sizeDelta;
            return MakeButton(card, name, label, primary, (size.x - 440) / 2, size.y - 96 - slot * 72, 440, 56);
        }

        static Slider MakeSlider(Transform card, string name, string label, float y)
        {
            Label(card, name + "Label", label, body, 30, TextRole.Body, TextAlignmentOptions.Left, 80, y, 200, 48);
            var go = DefaultControls.CreateSlider(new DefaultControls.Resources());
            go.name = name;
            go.transform.SetParent(card, false);
            Place(go, 300, y + 14, 400, 20);
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = UiLayer;
            foreach (var img in go.GetComponentsInChildren<Image>(true))
                img.color = img.name == "Background" ? PlaceholderPalette.NavyDeep : img.name == "Fill" ? PlaceholderPalette.Teal : PlaceholderPalette.Amber;
            var s = go.GetComponent<Slider>();
            s.value = AudioSettingsKeys.DefaultVolume;
            return s;
        }
    }
}
