using KluJam.Content;
using KluJam.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KluJam
{
    public class ChargeChangeScript : MonoBehaviour
    {
        public GameSession session;

        private int activeImageNumber;
        public Image targetImage;
        public Sprite[] Images;

        void Start()
        {
            activeImageNumber = 0;
            targetImage.sprite = Images[activeImageNumber];
        }

        void OnEnable()
        {
            session.Charged += OnCharged;
        }

        void OnDisable()
        {
            session.Charged -= OnCharged;
        }

        void OnCharged()
        {
            activeImageNumber++;
            if (activeImageNumber >= Images.Length)
            {
                activeImageNumber = 0;
            }
            targetImage.sprite = Images[activeImageNumber];
        }
    }
}
