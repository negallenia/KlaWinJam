using System;
using System.Collections.Generic;
using KluJam.Crafting;
using KluJam.UI;
using TMPro;
using UnityEngine;

namespace KluJam.Content
{
    [CreateAssetMenu(menuName = "KluJam/Game Content", fileName = "GameContent")]
    public class GameContent : ScriptableObject
    {
        public TimingSettings timing = new TimingSettings();
        public EncounterSettings encounter = new EncounterSettings();
        public BoardLook board = new BoardLook();
        public List<MaterialDefinition> materials = new List<MaterialDefinition>();
        public List<PhaseDefinition> phases = new List<PhaseDefinition>();
        public ArtBindings art = new ArtBindings();
        public FontBindings fonts = new FontBindings();
        public UiSkin skin;

        public MaterialDefinition FindMaterial(MaterialId id) => materials.Find(m => m.id == id);

        public string MaterialName(MaterialId id)
        {
            var m = FindMaterial(id);
            return m != null && !string.IsNullOrEmpty(m.displayName) ? m.displayName : id.ToString();
        }
    }

    // A list of frames played in a loop. One frame = a still sprite.
    [Serializable]
    public class SpriteAnim
    {
        public Sprite[] frames = new Sprite[0];
        public float fps = 2f;

        public bool HasFrames => frames != null && frames.Length > 0;

        public Sprite At(float time)
        {
            if (!HasFrames) return null;
            if (fps <= 0 || frames.Length == 1) return frames[0];
            return frames[(int)(time * fps) % frames.Length];
        }
    }

    [Serializable]
    public class TimingSettings
    {
        public float totalSeconds = 300f;
        public float tickSeconds = 1f;
        public float lowTimeSeconds = 60f;
        public int dialMarks = 12;
        public float needleSnapSeconds = 0.15f;
        public float phaseTransitionSeconds = 1f;
        public float cargoSecondsPerTile = 0.1f;
    }

    [Serializable]
    public class EncounterSettings
    {
        [Range(0, 1)] public float enemyStart = 0.06f;
        [Range(0, 1)] public float enemyCatch = 0.76f;
        [Range(0, 1)] public float shipPosition = 0.9f;
        public float enemyStepSeconds = 0.3f;
        public float enemySize = 150f;
        public float shipSize = 130f;
        public float bobPixels = 5f;
        public float bobSpeed = 1.6f;
        public int starCount = 70;
        public float starSpeed = 18f;
        public Vector2 starSize = new Vector2(2, 5);
        public Color starColor = new Color(1f, 0.96f, 0.85f, 0.85f);
        public SpriteAnim background = new SpriteAnim();
    }

    [Serializable]
    public class BoardLook
    {
        public Color empty = PlaceholderPalette.BoardEmpty;
        public Color tile = PlaceholderPalette.BoardTile;
        public Color fixedTile = PlaceholderPalette.BoardFixed;
        public Color blocked = PlaceholderPalette.BoardBlocked;
        public Color pipe = PlaceholderPalette.TrackConnected;
        public Color label = PlaceholderPalette.Navy;
        public Color highlight = new Color32(0xA5, 0xBD, 0x89, 0x99);
        public float gap = 2f;
        public float padding = 8f;
        public SpriteAnim pipeStraight = new SpriteAnim(); // drawn top to bottom
        public SpriteAnim pipeCorner = new SpriteAnim();   // drawn top to right
        public SpriteAnim tileBase = new SpriteAnim();
        public SpriteAnim tileEmpty = new SpriteAnim();
        public SpriteAnim tileBlocked = new SpriteAnim();
    }

    [Serializable]
    public class MaterialDefinition
    {
        public MaterialId id;
        public string displayName;
        public string shortLabel;
        public Color color = Color.white;
        public SpriteAnim sprite = new SpriteAnim();
        public AudioClip note;
    }

    [Serializable]
    public class PhaseDefinition
    {
        public string actLabel = "ACT I";
        public string title = "[Act title]";
        public string threat = "[Threat]";
        public string countermeasure = "[Countermeasure]";
        [TextArea(2, 4)] public string transmission = "[Transmission]";
        public List<MaterialId> recipe = new List<MaterialId>();

        public int columns = 13;
        public int rows = 7;
        public List<MaterialId> stations = new List<MaterialId>(); // what lands on the board, empty = the recipe
        [Range(0, 1)] public float pipeChance = 0.7f;
        [Range(0, 1)] public float blockedChance = 0.05f;
        public int seed; // 0 = different every run

        public Sprite gadgetIcon;
        public Sprite attackIcon;
        public AudioClip attackCue;
    }

    [Serializable]
    public class ArtBindings
    {
        public SpriteAnim alien = new SpriteAnim();
        public SpriteAnim ship = new SpriteAnim();
        public SpriteAnim fabricator = new SpriteAnim();
        public SpriteAnim fabricatorLit = new SpriteAnim();
        public SpriteAnim source = new SpriteAnim();
        public SpriteAnim cargo = new SpriteAnim();
    }

    [Serializable]
    public class FontBindings
    {
        public TMP_FontAsset heading;
        public TMP_FontAsset body;
    }
}
