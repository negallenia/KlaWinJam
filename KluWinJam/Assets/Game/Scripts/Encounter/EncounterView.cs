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

        public RectTransform Projectile;
        public RectTransform[] Attack;
        public RectTransform[] Effect;

        private EnemyAttack currentAttack;


        EncounterSettings Settings => session.content.encounter;


        void Start()
        {
            float width = window.rect.width;
            enemy.anchoredPosition = new Vector2(width * 0.1f, enemy.anchoredPosition.y);
            ship.anchoredPosition = new Vector2(width * 0.92f, ship.anchoredPosition.y);
        }

        void OnEnable()
        {
            session.Ticked += OnTick;
            session.StateChanged += OnState;
            session.PhaseStarted += OnPhase;
            session.AttackTriggered += OnAttack;
        }

        void OnDisable()
        {
            session.Ticked -= OnTick;
            session.StateChanged -= OnState;
            session.PhaseStarted -= OnPhase;
            session.AttackTriggered += OnAttack;
        }

        void OnTick(int tick)
        {
            enemy.anchoredPosition = new Vector2 (
                enemy.anchoredPosition.x + session.enemyStep,
                enemy.anchoredPosition.y);

            if (enemy.anchoredPosition.x >= ship.anchoredPosition.x)
            {
                session.FailGame();
            }
            //from = EnemyX;
            //to = Mathf.Lerp(Settings.enemyStart, Settings.enemyCatch, session.Clock.Progress);
            //stepT = 0f;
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
            else if (s == GameState.Success) status.text = "ESCAPED!";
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

            //float w = window.rect.width;
            /* vertical bob */
            enemy.anchoredPosition =  new Vector2(enemy.anchoredPosition.x, Mathf.Sin(t * e.bobSpeed) * e.bobPixels);
            //enemy.anchoredPosition = new Vector2(EnemyX * w, Mathf.Sin(t * e.bobSpeed) * e.bobPixels);
            ship.anchoredPosition = new Vector2(ship.anchoredPosition.x, Mathf.Sin(t * e.bobSpeed + 1.7f) * e.bobPixels);
            enemy.sizeDelta = Vector2.one * e.enemySize;
            ship.sizeDelta = Vector2.one * e.shipSize;

            background.sprite = e.background.At(t);
            background.enabled = e.background.HasFrames;

            /* draw projectile */
            if (currentAttack != EnemyAttack.None &&
                Attack[(int)currentAttack] != null &&
                Attack[(int)currentAttack].gameObject.activeSelf &&
                currentAttack != EnemyAttack.Lazer)
            {
                Projectile.anchoredPosition = Vector2.MoveTowards(
                    Projectile.anchoredPosition,
                    ship.anchoredPosition,
                    session.projectileSpeed
                );

                if (Vector2.Distance(Projectile.anchoredPosition, ship.anchoredPosition) < 0.1f)
                {
                    Attack[(int)currentAttack].gameObject.SetActive(false);
                    Effect[(int)currentAttack].gameObject.SetActive(true);
                }
            }
        }

        // public enum EnemyAttack { None, Poison, Tentacle, Lazer, Singing, Swarm, Freeze, Hit, EnergyDrain }
        void OnAttack(EnemyAttack attack)
        {
            resetProjectile();

            currentAttack = attack;
            if (attack == EnemyAttack.None)
            {
                return;
            }

             
            Attack[(int)attack].gameObject.SetActive(true);
            if (attack == EnemyAttack.Lazer)
            {
                Effect[(int)attack].gameObject.SetActive(true);
            }
        }

        private void resetProjectile()
        {
            Projectile.anchoredPosition = enemy.anchoredPosition;
            for (int i = 1; i < Attack.Length; i++)
            {
                Attack[i].gameObject.SetActive(false);
            }
        }
    }
}
