using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace KluJam.UI
{
    [ExecuteAlways]
    [RequireComponent(typeof(Image))]
    public class SkinImage : MonoBehaviour
    {
        public UiSkin skin;
        public UiRole role;
        public bool inset;
        public Sprite fallbackSprite;
        [FormerlySerializedAs("placeholderBevel")] public GameObject bevel;

        void OnEnable() => Apply();

#if UNITY_EDITOR
        void OnValidate() => UnityEditor.EditorApplication.delayCall += () => { if (this) Apply(); };
#endif

        public void Apply()
        {
            if (skin == null) return;
            var img = GetComponent<Image>();
            var art = skin.Get(role);
            img.sprite = art != null ? art : fallbackSprite;
            img.type = img.sprite != null && img.sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            img.pixelsPerUnitMultiplier = skin.pixelsPerUnitMultiplier;
            img.color = art != null ? Color.white : skin.ColorFor(role);

            if (bevel == null) return;
            bevel.SetActive(art == null);
            foreach (var line in bevel.GetComponentsInChildren<Image>(true))
            {
                if (line.name.StartsWith("Glow")) line.color = skin.glow;
                else if (line.name == "Top" || line.name == "Left") line.color = inset ? skin.bevelDark : skin.bevelLight;
                else line.color = inset ? skin.bevelLight : skin.bevelDark;
            }
        }
    }
}
