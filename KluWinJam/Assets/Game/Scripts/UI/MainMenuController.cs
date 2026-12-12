using KluJam.Audio;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KluJam.UI
{
    public class MainMenuController : MonoBehaviour
    {
        public string gameplayScene = "01_Gameplay";
        public Button playButton, howToPlayButton, settingsButton, creditsButton;
        public Button[] backButtons = new Button[0];
        public GameObject modalRoot, howToPlayPanel, settingsPanel, creditsPanel;
        public Slider musicSlider, sfxSlider;

        void OnEnable()
        {
            playButton.onClick.AddListener(Play);
            howToPlayButton.onClick.AddListener(() => Open(howToPlayPanel));
            settingsButton.onClick.AddListener(() => Open(settingsPanel));
            creditsButton.onClick.AddListener(() => Open(creditsPanel));
            foreach (var b in backButtons) b.onClick.AddListener(() => Open(null));

            musicSlider.SetValueWithoutNotify(AudioSettingsKeys.Music);
            sfxSlider.SetValueWithoutNotify(AudioSettingsKeys.Sfx);
            musicSlider.onValueChanged.AddListener(v => PlayerPrefs.SetFloat(AudioSettingsKeys.MusicVolume, v));
            sfxSlider.onValueChanged.AddListener(v => PlayerPrefs.SetFloat(AudioSettingsKeys.SfxVolume, v));
            Open(null);
        }

        public void Play() => SceneManager.LoadScene(gameplayScene);
        public void ShowSettings() => Open(settingsPanel);
        public void CloseModal() => Open(null);

        void Open(GameObject panel)
        {
            howToPlayPanel.SetActive(panel == howToPlayPanel);
            settingsPanel.SetActive(panel == settingsPanel);
            creditsPanel.SetActive(panel == creditsPanel);
            modalRoot.SetActive(panel != null);
        }
    }
}
