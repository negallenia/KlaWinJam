using UnityEngine;
using UnityEngine.UI;

namespace KluJam.UI
{
    // Clock-style dial. The needle jumps once per tick with a small overshoot.
    public class TimerDial : MonoBehaviour
    {
        public RectTransform marks, needle;
        public Image needleImage;
        public UiSkin skin;

        float from, to, angle, t = 1f, snap = 0.15f;

        public void Build(int count)
        {
            foreach (Transform c in marks) Destroy(c.gameObject);
            float radius = ((RectTransform)transform).rect.width * 0.5f - 5f;
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Mark", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(marks, false);
                var rt = (RectTransform)go.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(2, i % 3 == 0 ? 8 : 5);
                var rot = Quaternion.Euler(0, 0, -360f * i / count);
                rt.localRotation = rot;
                rt.anchoredPosition = rot * Vector2.up * radius;
                var img = go.GetComponent<Image>();
                img.raycastTarget = false;
                img.color = skin != null ? skin.dialMarkColor : Color.white;
            }
        }

        public void Show(float progress, bool low, float snapSeconds, bool instant = false)
        {
            from = angle;
            to = -360f * progress;
            snap = snapSeconds;
            t = instant ? 1f : 0f;
            if (instant) SetAngle(to);
            if (skin != null) needleImage.color = low ? skin.warning : skin.dialNeedleColor;
        }

        void Update()
        {
            if (t >= 1f) return;
            t = Mathf.Min(1f, t + Time.unscaledDeltaTime / Mathf.Max(0.01f, snap));
            float k = t - 1f;
            float ease = 1f + 2.7f * k * k * k + 1.7f * k * k; // ease-out with a bit of overshoot
            SetAngle(Mathf.LerpUnclamped(from, to, ease));
        }

        void SetAngle(float a)
        {
            angle = a;
            needle.localEulerAngles = new Vector3(0, 0, a);
        }
    }
}
