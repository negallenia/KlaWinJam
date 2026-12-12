using TMPro;
using UnityEngine;

namespace KluJam.UI
{
    [ExecuteAlways]
    [RequireComponent(typeof(TMP_Text))]
    public class SkinText : MonoBehaviour
    {
        public UiSkin skin;
        public TextRole role;

        void OnEnable() => Apply();

#if UNITY_EDITOR
        void OnValidate() => UnityEditor.EditorApplication.delayCall += () => { if (this) Apply(); };
#endif

        public void Apply()
        {
            if (skin != null) GetComponent<TMP_Text>().color = skin.TextColor(role);
        }
    }
}
