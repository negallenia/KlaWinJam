using KluJam.Content;
using KluJam.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KluJam
{
    public class PrefabChangeScript : MonoBehaviour
    {
        private int activeImageNumber;
        private GameSession session;
        public Image targetImage;
        public Sprite[] Images;

        public void Initialize(GameSession gameSession)
        {
            session = gameSession;

            activeImageNumber = 0;
            targetImage.sprite = Images[activeImageNumber];

            session.Ticked += OnTick;
        }

        private void OnDestroy()
        {
            if (session != null)
            {
                session.Ticked -= OnTick;
            }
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