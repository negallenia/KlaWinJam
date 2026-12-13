using System.Collections.Generic;
using KluJam.Core;
using KluJam.Content;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KluJam.UI
{
    public class GameHud : MonoBehaviour
    {
        public GameSession session;
        public TMP_Text phaseText, timeText, hintText;
        public TimerDial dial;
        public Button pauseButton, resetButton, dispatchButton, warpButton;
        public RectTransform warpSegments;
        public WarpSegmentView segmentPrefab;

        public GameObject introPanel, pausePanel, failurePanel, transitionPanel, endingPanel;
        public Button continueButton, resumeButton, restartButton, pauseMenuButton;
        public Button retryButton, failNewRunButton, failMenuButton;
        public Button replayButton, endNewRunButton, endMenuButton;
        public TMP_Text transitionText, endingStats;

        readonly List<WarpSegmentView> segments = new List<WarpSegmentView>();

        GameContent Content => session.content;

        void OnEnable()
        {
            session.StateChanged += OnState;
            session.PhaseStarted += OnPhase;
            session.TimeChanged += UpdateTime;
            session.Ticked += OnTick;
            session.WarpProgress += OnWarp;

            pauseButton.onClick.AddListener(session.RequestPause);
            resetButton.onClick.AddListener(session.ResetBoard);
            dispatchButton.onClick.AddListener(session.RequestDispatch);
            warpButton.onClick.AddListener(session.RequestWarp);
            continueButton.onClick.AddListener(session.Continue);
            resumeButton.onClick.AddListener(session.Resume);
            //restartButton.onClick.AddListener(session.RetrySameSeed);
            pauseMenuButton.onClick.AddListener(session.GoToMenu);
            //retryButton.onClick.AddListener(session.RetrySameSeed);
            //failNewRunButton.onClick.AddListener(session.NewRun);
            failMenuButton.onClick.AddListener(session.GoToMenu);
            //replayButton.onClick.AddListener(session.RetrySameSeed);
            //endNewRunButton.onClick.AddListener(session.NewRun);
            endMenuButton.onClick.AddListener(session.GoToMenu);
        }

        void OnDisable()
        {
            session.StateChanged -= OnState;
            session.PhaseStarted -= OnPhase;
            session.TimeChanged -= UpdateTime;
            session.Ticked -= OnTick;
            session.WarpProgress -= OnWarp;
        }

        void Start() => dial.Build(Content.timing.dialMarks);

        void OnState(GameState s)
        {
            bool planning = s == GameState.Planning;
            dispatchButton.interactable = planning;
            resetButton.interactable = planning;
            pauseButton.interactable = planning || s == GameState.Dispatching || s == GameState.PhaseTransition;
            warpButton.gameObject.SetActive(s == GameState.WarpReady);

            introPanel.SetActive(s == GameState.Intro);
            pausePanel.SetActive(s == GameState.Paused);
            failurePanel.SetActive(s == GameState.Failed);
            transitionPanel.SetActive(s == GameState.PhaseTransition);
            endingPanel.SetActive(s == GameState.Success);

            hintText.text = planning ? "Click tracks to rotate them." : s == GameState.WarpReady ? "Warp drive ready!" : "";
            if (s == GameState.PhaseTransition) transitionText.text = session.Phase.countermeasure + " crafted!";
            if (s == GameState.Success) endingStats.text = TimeString(session.Clock.Remaining) + " left";
            if (s == GameState.Intro)
            {
                UpdateTime();
                dial.Show(0, false, 0, true);
            }
        }

        void OnPhase(int index, PhaseDefinition p) => phaseText.text = p.actLabel + " / " + Roman(Content.phases.Count);

        void OnTick(int tick)
        {
            dial.Show(session.Clock.Progress, IsLow, Content.timing.needleSnapSeconds);
        }

        void UpdateTime()
        {
            timeText.text = TimeString(session.Clock.Remaining);
            var skin = Content.skin;
            if (skin != null) timeText.color = IsLow ? skin.warning : skin.heading;
        }

        bool IsLow => session.Clock.Remaining <= Content.timing.lowTimeSeconds;

        void OnWarp(int done, int total)
        {
            while (segments.Count < total) segments.Add(Instantiate(segmentPrefab, warpSegments));
            while (segments.Count > total)
            {
                Destroy(segments[segments.Count - 1].gameObject);
                segments.RemoveAt(segments.Count - 1);
            }
            for (int i = 0; i < segments.Count; i++) segments[i].SetFilled(i < done);
        }

        public static string TimeString(float seconds)
        {
            int s = Mathf.CeilToInt(seconds);
            return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
        }

        public static string Roman(int n)
        {
            string[] ones = { "", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX" };
            return n < 10 ? ones[n] : n.ToString();
        }
    }
}
