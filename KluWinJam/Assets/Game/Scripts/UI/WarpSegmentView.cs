using UnityEngine;
using UnityEngine.UI;

namespace KluJam.UI
{
    public class WarpSegmentView : MonoBehaviour
    {
        public Image fill;

        public void SetFilled(bool on) => fill.enabled = on;
    }
}
