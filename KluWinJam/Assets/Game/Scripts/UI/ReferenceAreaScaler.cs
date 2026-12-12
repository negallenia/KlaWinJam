using UnityEngine;

namespace KluJam.UI
{
    // Keeps the 1920x1080 layout and scales it down to fit any window (supposedly)
    [ExecuteAlways]
    public class ReferenceAreaScaler : MonoBehaviour
    {
        public Vector2 referenceSize = new Vector2(1920, 1080);
        Vector2 lastParent;

        void OnEnable() => lastParent = Vector2.zero;

        void LateUpdate()
        {
            var rt = (RectTransform)transform;
            var parent = (RectTransform)rt.parent;
            if (parent == null || parent.rect.size == lastParent) return;
            lastParent = parent.rect.size;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = referenceSize;
            rt.anchoredPosition = Vector2.zero;
            float s = Mathf.Min(lastParent.x / referenceSize.x, lastParent.y / referenceSize.y);
            if (s > 0) rt.localScale = new Vector3(s, s, 1);
        }
    }
}
