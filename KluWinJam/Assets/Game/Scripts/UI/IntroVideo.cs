using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

namespace KluJam
{
    public class IntroVideo : MonoBehaviour
    {
        public VideoPlayer player;
        public Button skipButton;
        public string fileName = "intro-space-serenade.mp4";
        public string nextScene = "01_Gameplay";
        public float showSkipAfter = 0.5f;
        public float giveUpAfter = 5f;
        float timer;
        bool started, leaving;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            skipButton.onClick.AddListener(Leave);
            skipButton.gameObject.SetActive(false);

            player.source = VideoSource.Url;
            player.url = Application.streamingAssetsPath + "/" + fileName;
            player.isLooping = false;
            player.prepareCompleted += p => { started = true; p.Play(); };
            player.loopPointReached += p => Leave();
            player.errorReceived += (p, msg) => { Debug.LogWarning("Intro video: " + msg); Leave(); };
            player.Prepare();
        }

        // Update is called once per frame
        void Update()
        {
            timer += Time.unscaledDeltaTime;
            if (timer > showSkipAfter && !leaving) skipButton.gameObject.SetActive(true);
            if (!started && timer > giveUpAfter) Leave();
            var k = Keyboard.current;
            if (k != null && (k.escapeKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame))
                Leave();
        }

        void Leave()
        {
            if (leaving) return;
            leaving = true;
            player.Stop();
            SceneManager.LoadScene(nextScene);
        }
    }
}
