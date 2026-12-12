using KluJam.Core;
using KluJam.Crafting;
using KluJam.Puzzle;
using UnityEngine;

namespace KluJam.Audio
{
    public static class AudioSettingsKeys
    {
        public const string MusicVolume = "klujam.musicVolume";
        public const string SfxVolume = "klujam.sfxVolume";
        public const float DefaultVolume = 0.8f;
        public static float Music => PlayerPrefs.GetFloat(MusicVolume, DefaultVolume);
        public static float Sfx => PlayerPrefs.GetFloat(SfxVolume, DefaultVolume);
    }

    // All clips are optional, missing ones just don't play.
    public class GameAudio : MonoBehaviour
    {
        public GameSession session;
        public AudioSource musicSource, sfxSource;
        public AudioClip music, tick, rotate, collect, phaseDone, warpReady, warp, caught;

        void OnEnable()
        {
            session.Ticked += OnTick;
            session.TileRotated += OnRotate;
            session.MaterialCollected += OnCollect;
            session.WarpProgress += OnWarp;
            session.StateChanged += OnState;
        }

        void OnDisable()
        {
            session.Ticked -= OnTick;
            session.TileRotated -= OnRotate;
            session.MaterialCollected -= OnCollect;
            session.WarpProgress -= OnWarp;
            session.StateChanged -= OnState;
        }

        void Start()
        {
            musicSource.volume = AudioSettingsKeys.Music;
            sfxSource.volume = AudioSettingsKeys.Sfx;
            if (music == null) return;
            musicSource.clip = music;
            musicSource.loop = true;
            musicSource.Play();
        }

        void OnTick(int t) => Play(tick);
        void OnRotate(GridCoord c) => Play(rotate);

        void OnCollect(int slot, MaterialId m)
        {
            var def = session.content.FindMaterial(m);
            Play(def != null && def.note != null ? def.note : collect);
        }

        void OnWarp(int done, int total)
        {
            if (done > 0) Play(phaseDone);
        }

        void OnState(GameState s)
        {
            if (s == GameState.Paused) musicSource.Pause();
            else musicSource.UnPause();
            if (s == GameState.WarpReady) Play(warpReady);
            if (s == GameState.Success) Play(warp);
            if (s == GameState.Failed) Play(caught);
        }

        void Play(AudioClip c)
        {
            if (c != null) sfxSource.PlayOneShot(c);
        }
    }
}
