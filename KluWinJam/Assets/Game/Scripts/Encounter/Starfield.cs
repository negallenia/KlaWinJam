using System.Collections.Generic;
using KluJam.Content;
using UnityEngine;
using UnityEngine.UI;

namespace KluJam.Encounter
{
    // (plain dots) drifting past the window until there's a real background
    public class Starfield : MonoBehaviour
    {
        public GameContent content;
        readonly List<RectTransform> stars = new List<RectTransform>();
        readonly List<float> speed = new List<float>();

        void Start()
        {
            var e = content.encounter;
            var r = ((RectTransform)transform).rect;
            for (int i = 0; i < e.starCount; i++)
            {
                var go = new GameObject("Star", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(transform, false);
                var rt = (RectTransform)go.transform;
                rt.anchorMin = rt.anchorMax = Vector2.zero;
                float size = Mathf.Round(Random.Range(e.starSize.x, e.starSize.y));
                rt.sizeDelta = new Vector2(size, size);
                rt.anchoredPosition = new Vector2(Random.value * r.width, Random.value * r.height);
                var img = go.GetComponent<Image>();
                img.raycastTarget = false;
                var c = e.starColor;
                c.a *= Random.Range(0.35f, 1f);
                img.color = c;
                stars.Add(rt);
                speed.Add(e.starSpeed * size / Mathf.Max(1, e.starSize.y)); // big = close = faster
            }
        }

        void Update()
        {
            float w = ((RectTransform)transform).rect.width;
            for (int i = 0; i < stars.Count; i++)
            {
                var p = stars[i].anchoredPosition;
                p.x -= speed[i] * Time.deltaTime;
                if (p.x < -6) p.x += w + 12;
                stars[i].anchoredPosition = p;
            }
        }
    }
}
