using System.Collections.Generic;
using System.IO;
using System.Linq;
using KluJam.Content;
using KluJam.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace KluJam.EditorTools
{
    internal static class KluJamUiBuild
    {
        public const string Root = "Assets/Game";
        public const string Art = Root + "/Art";
        public const string ContentPath = Root + "/Data/GameContent.asset";
        public const string SkinPath = Root + "/Data/UiSkin.asset";
        public const string HeadingTmp = Art + "/Fonts/PixelifySans SDF.asset";
        public const string BodyTmp = Art + "/Fonts/VT323 SDF.asset";
        public const int UiLayer = 5;

        public static string[] AlienFrames => new[] { Art + "/Encounter/monster1.png", Art + "/Encounter/monster2.png" };
        public static string[] ShipFrames => new[] { Art + "/Encounter/ship1.png", Art + "/Encounter/ship2.png" };
        public static string[] BurnerIdle => new[] { Art + "/Board/burner2.png" };
        public static string[] BurnerLit => new[] { Art + "/Board/burner1.png" };

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        public static void PixelArtImport()
        {
            foreach (var path in AlienFrames.Concat(ShipFrames).Concat(BurnerIdle).Concat(BurnerLit))
            {
                if (!(AssetImporter.GetAtPath(path) is TextureImporter ti) || ti.filterMode == FilterMode.Point) continue;
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.filterMode = FilterMode.Point;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.mipmapEnabled = false;
                ti.SaveAndReimport();
            }
        }

        public static SpriteAnim Anim(string[] paths, float fps) => new SpriteAnim
        {
            frames = paths.Select(AssetDatabase.LoadAssetAtPath<Sprite>).Where(s => s != null).ToArray(),
            fps = fps,
        };

        public static TMP_FontAsset MakeFont(string ttf, string asset)
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(asset);
            if (existing) return existing;
            var font = AssetDatabase.LoadAssetAtPath<Font>(ttf);
            if (!font) return TMP_Settings.defaultFontAsset;
            var fa = TMP_FontAsset.CreateFontAsset(font, 64, 6, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic);
            fa.name = Path.GetFileNameWithoutExtension(asset);
            AssetDatabase.CreateAsset(fa, asset);
            fa.atlasTexture.name = fa.name + " Atlas";
            fa.material.name = fa.name + " Material";
            AssetDatabase.AddObjectToAsset(fa.atlasTexture, fa);
            AssetDatabase.AddObjectToAsset(fa.material, fa);
            fa.TryAddCharacters(" !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~");
            AssetDatabase.SaveAssets();
            return fa;
        }

        public static UiSkin Skin()
        {
            var skin = AssetDatabase.LoadAssetAtPath<UiSkin>(SkinPath);
            if (skin) return skin;
            skin = ScriptableObject.CreateInstance<UiSkin>();
            AssetDatabase.CreateAsset(skin, SkinPath);
            return skin;
        }

        // fills anything new/empty in the content asset, leaves the rest alone
        public static void FillContent(GameContent c, UiSkin skin)
        {
            if (!c.art.alien.HasFrames) c.art.alien = Anim(AlienFrames, 2);
            if (!c.art.ship.HasFrames) c.art.ship = Anim(ShipFrames, 4);
            if (!c.art.fabricator.HasFrames) c.art.fabricator = Anim(BurnerIdle, 0);
            if (!c.art.fabricatorLit.HasFrames) c.art.fabricatorLit = Anim(BurnerLit, 0);
            if (c.materials.Count == 0) c.materials = DefaultContent.CreateMaterials();
            foreach (var m in c.materials)
            {
                if (m.sprite == null) m.sprite = new SpriteAnim();
                if (m.color.a == 0) m.color = PlaceholderPalette.ForMaterial(m.id);
            }

            var defaults = DefaultContent.CreatePhases();
            if (c.phases.Count == 0) c.phases = defaults;
            for (int i = 0; i < c.phases.Count && i < defaults.Count; i++)
            {
                var p = c.phases[i];
                if (p.columns == 13 && p.rows == 7) { p.columns = defaults[i].columns; p.rows = defaults[i].rows; }
                if (p.stations.Count == 0 && p.recipe.SequenceEqual(defaults[i].recipe)) p.stations = defaults[i].stations;
            }

            c.fonts.heading = MakeFont(Art + "/Fonts/PixelifySans-Regular.ttf", HeadingTmp);
            c.fonts.body = MakeFont(Art + "/Fonts/VT323-Regular.ttf", BodyTmp);
            if (c.skin == null) c.skin = skin;
            EditorUtility.SetDirty(c);
        }

        public static GameObject Ui(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = UiLayer };
            if (parent) go.transform.SetParent(parent, false);
            return go;
        }

        // top-left anchored rect in 1920x1080 coordinates, relative to the parent's top-left
        public static RectTransform Place(GameObject go, float x, float y, float w, float h, float px = 0, float py = 0)
        {
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x - px, -(y - py));
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        public static void Stretch(GameObject go, float l = 0, float t = 0, float r = 0, float b = 0)
        {
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b);
            rt.offsetMax = new Vector2(-r, -t);
        }

        public static void Anchor(GameObject go, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot ?? anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        public static Image Img(GameObject go, Color c, bool raycast = false)
        {
            var img = go.AddComponent<Image>();
            img.color = c;
            img.raycastTarget = raycast;
            return img;
        }

        public static TextMeshProUGUI Tmp(GameObject go, string text, TMP_FontAsset font, float size, UiSkin skin, TextRole role, TextAlignmentOptions align)
        {
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.font = font;
            t.fontSize = size;
            t.alignment = align;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            t.richText = false;
            var st = go.AddComponent<SkinText>();
            st.skin = skin;
            st.role = role;
            st.Apply();
            return t;
        }

        static void Line(Transform parent, string name, Vector2 min, Vector2 max, Vector2 offMin, Vector2 offMax)
        {
            var go = Ui(name, parent);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = offMin;
            rt.offsetMax = offMax;
            Img(go, Color.white);
        }

        // gives the object a skin role; flat colour + chunky bevel until there's a sprite for it
        public static SkinImage Skinned(GameObject go, UiSkin skin, UiRole role, bool bevel = true, bool inset = false, bool glow = false, float t = 4)
        {
            if (!go.GetComponent<Image>()) Img(go, Color.white);
            GameObject frame = null;
            if (bevel)
            {
                frame = Ui("Bevel", go.transform);
                Stretch(frame);
                Line(frame.transform, "Top", new Vector2(0, 1), Vector2.one, new Vector2(0, -t), Vector2.zero);
                Line(frame.transform, "Left", Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(t, 0));
                Line(frame.transform, "Bottom", Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, t));
                Line(frame.transform, "Right", new Vector2(1, 0), Vector2.one, new Vector2(-t, 0), Vector2.zero);
                if (glow)
                {
                    Line(frame.transform, "GlowTop", new Vector2(0, 1), Vector2.one, new Vector2(t, -t - 2), new Vector2(-t, -t));
                    Line(frame.transform, "GlowBottom", Vector2.zero, new Vector2(1, 0), new Vector2(t, t), new Vector2(-t, t + 2));
                    Line(frame.transform, "GlowLeft", Vector2.zero, new Vector2(0, 1), new Vector2(t, t), new Vector2(t + 2, -t));
                    Line(frame.transform, "GlowRight", new Vector2(1, 0), Vector2.one, new Vector2(-t - 2, t), new Vector2(-t, -t));
                }
                frame.transform.SetAsFirstSibling();
            }

            var s = go.AddComponent<SkinImage>();
            s.skin = skin;
            s.role = role;
            s.inset = inset;
            s.bevel = frame;
            s.Apply();
            return s;
        }

        public static string PathOf(Transform t)
        {
            var parts = new List<string>();
            for (; t != null; t = t.parent) parts.Insert(0, t.name);
            return string.Join("/", parts);
        }
    }
}
