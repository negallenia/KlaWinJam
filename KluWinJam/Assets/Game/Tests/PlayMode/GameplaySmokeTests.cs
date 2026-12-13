using System;
using System.Collections;
using System.Linq;
using KluJam.Core;
using KluJam.Encounter;
using KluJam.Puzzle;
using KluJam.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace KluJam.Tests
{
    public class GameplaySmokeTests
    {
        /*
        static IEnumerator Load(string scene)
        {
            if (!Application.CanStreamedLevelBeLoaded(scene)) Assert.Ignore(scene + " isn't in the build list yet");
            SceneManager.LoadScene(scene);
            yield return null;
            yield return null;
        }

        static IEnumerator Until(Func<bool> done, float seconds = 10)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done())
            {
                if (Time.realtimeSinceStartup > end) Assert.Fail("timed out");
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator ClockTicksAndTheEnemyMovesCloser()
        {
            yield return Load("01_Gameplay");
            var session = Object.FindAnyObjectByType<GameSession>();
            var encounter = Object.FindAnyObjectByType<EncounterView>();
            Assert.AreEqual(GameState.Intro, session.State);
            float startX = encounter.EnemyX;

            session.Continue();
            yield return Until(() => session.Clock.Ticks >= 2);
            yield return new WaitForSeconds(0.5f);
            Assert.Less(session.Clock.Remaining, session.content.timing.totalSeconds);
            Assert.Greater(encounter.EnemyX, startX);
        }

        [UnityTest]
        public IEnumerator TilesRotateAndPauseFreezesTheClock()
        {
            yield return Load("01_Gameplay");
            var session = Object.FindAnyObjectByType<GameSession>();
            session.Continue();
            var b = session.board.Board;
            int i = Array.FindIndex(b.tiles, t => t.rotatable);
            var c = new GridCoord(i % b.columns, i / b.columns);
            int before = b.rotation[i];
            session.RequestRotation(c);
            Assert.AreEqual((before + 1) % 4, b.rotation[i]);

            session.RequestPause();
            float left = session.Clock.Remaining;
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(left, session.Clock.Remaining);
            session.RequestRotation(c);
            Assert.AreEqual((before + 1) % 4, b.rotation[i], "no rotating while paused");
            session.Resume();
            Assert.AreEqual(GameState.Planning, session.State);
        }

        [UnityTest]
        public IEnumerator CompletingEveryPhaseLetsYouWarpOut()
        {
            yield return Load("01_Gameplay");
            var session = Object.FindAnyObjectByType<GameSession>();
            session.Continue();
            int phases = session.content.phases.Count;
            for (int p = 0; p < phases; p++)
            {
                Assert.AreEqual(p, session.PhaseIndex);
                Assert.AreEqual(session.Phase.columns, session.board.Board.columns);
                session.CompletePhase();
                if (p < phases - 1) yield return Until(() => session.State == GameState.Planning);
            }

            Assert.AreEqual(GameState.WarpReady, session.State);
            session.RequestWarp();
            Assert.AreEqual(GameState.Success, session.State);
            session.RetrySameSeed();
            Assert.AreEqual(GameState.Intro, session.State);
            Assert.AreEqual(0, session.CompletedPhases);
        }

        [UnityTest]
        public IEnumerator MenuPlayOpensTheGame()
        {
            yield return Load("00_MainMenu");
            Object.FindAnyObjectByType<MainMenuController>().Play();
            yield return Until(() => Object.FindAnyObjectByType<GameSession>() != null);
            yield return null;
            Assert.AreEqual(1, Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsInactive.Exclude).Length);
        }
        */
    }
}
