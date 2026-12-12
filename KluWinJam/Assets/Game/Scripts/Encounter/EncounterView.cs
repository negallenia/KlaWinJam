using KluJam.Content;
using KluJam.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KluJam.Encounter
{
    //  space window: the enemy moves toward the ship one step per clock tick
    // the algorighm is in GameSession, this just shows the current state of the encounter
    public class EncounterView : MonoBehaviour
    {
        public GameSession session;
        public RectTransform window, enemy, ship;
        public Image enemyImage, shipImage, background;
        public TMP_Text status;

        float from, to, stepT = 1f;
        public float EnemyX { get; private set; }

        EncounterSettings Settings => session.content.encounter;

        void OnEnable()
        {
            session.Ticked += OnTick;
            session.StateChanged += OnState;
            session.PhaseStarted += OnPhase;
        }

        void OnDisable()
        {
            session.Ticked -= OnTick;
            session.StateChanged -= OnState;
            session.PhaseStarted -= OnPhase;
        }

        void OnTick(int tick)
        {
            from = EnemyX;
            to = Mathf.Lerp(Settings.enemyStart, Settings.enemyCatch, session.Clock.Progress);
            stepT = 0f;
        }

        void OnPhase(int i, PhaseDefinition p) => status.text = p.threat;

        void OnState(GameState s)
        {
            if (s == GameState.Intro)
            {
                EnemyX = to = Settings.enemyStart;
                stepT = 1f;
            }
            else if (s == GameState.WarpReady) status.text = "WARP READY";
            else if (s == GameState.Ending) status.text = "ESCAPED!";
            else if (s == GameState.Failed) status.text = "[Caught text]";
        }

        void Update()
        {
            var e = Settings;
            var art = session.content.art;
            float t = Time.time;

            if (stepT < 1f)
            {
                stepT = Mathf.Min(1f, stepT + Time.deltaTime / Mathf.Max(0.01f, e.enemyStepSeconds));
                EnemyX = Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, stepT));
            }

            float w = window.rect.width;
            enemy.anchoredPosition = new Vector2(EnemyX * w, Mathf.Sin(t * e.bobSpeed) * e.bobPixels);
            ship.anchoredPosition = new Vector2(e.shipPosition * w, Mathf.Sin(t * e.bobSpeed + 1.7f) * e.bobPixels);
            enemy.sizeDelta = Vector2.one * e.enemySize;
            ship.sizeDelta = Vector2.one * e.shipSize;

            //enemyImage.sprite = art.alien.At(t);
            //enemyImage.enabled = art.alien.HasFrames;
            //shipImage.sprite = art.ship.At(t);
            //shipImage.enabled = art.ship.HasFrames;
            background.sprite = e.background.At(t);
            background.enabled = e.background.HasFrames;
        }
    }
}
