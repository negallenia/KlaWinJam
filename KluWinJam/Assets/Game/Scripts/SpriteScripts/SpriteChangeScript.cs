using KluJam.Content;
using KluJam.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KluJam
{
    public class SpriteChangeScript : MonoBehaviour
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
            session.Ticked += OnTick;
        }

        void OnDisable()
        {
            session.Ticked -= OnTick;
        }

        void OnTick(int tick)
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
