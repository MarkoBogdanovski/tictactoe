using UnityEngine;
using XOTicTacToe.Data;

namespace XOTicTacToe.Services
{
    public sealed class AudioService
    {
        private readonly AudioSource musicSource;
        private readonly AudioSource sfxSource;
        private readonly AudioClip buttonClip;
        private readonly AudioClip popupClip;
        private readonly AudioClip placeClip;
        private readonly AudioClip winClip;

        public AudioService(MonoBehaviour host, AppSettings settings)
        {
            GameObject audioRoot = new GameObject("AudioService");
            Object.DontDestroyOnLoad(audioRoot);
            musicSource = audioRoot.AddComponent<AudioSource>();
            sfxSource = audioRoot.AddComponent<AudioSource>();

            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.volume = 0.18f;
            sfxSource.playOnAwake = false;
            sfxSource.volume = 0.85f;

            buttonClip = CreateTone(880f, 0.06f, 0.05f);
            popupClip = CreateTone(620f, 0.08f, 0.08f);
            placeClip = CreateTone(420f, 0.09f, 0.12f);
            winClip = CreateSweep(380f, 760f, 0.32f, 0.16f);
            musicSource.clip = CreateMusicLoop();

            ApplySettings(settings);
        }

        public void ApplySettings(AppSettings settings)
        {
            musicSource.mute = !settings.musicEnabled;
            sfxSource.mute = !settings.sfxEnabled;

            if (settings.musicEnabled && !musicSource.isPlaying)
            {
                musicSource.Play();
            }
            else if (!settings.musicEnabled && musicSource.isPlaying)
            {
                musicSource.Stop();
            }
        }

        public void PlayButton() => PlayClip(buttonClip);
        public void PlayPopup() => PlayClip(popupClip);
        public void PlayPlace() => PlayClip(placeClip);
        public void PlayWin() => PlayClip(winClip);

        private void PlayClip(AudioClip clip)
        {
            if (clip != null && !sfxSource.mute)
            {
                sfxSource.PlayOneShot(clip);
            }
        }

        private AudioClip CreateTone(float frequency, float duration, float amplitude)
        {
            int sampleRate = 44100;
            int length = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[length];
            for (int i = 0; i < length; i++)
            {
                float envelope = 1f - (i / (float)length);
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * amplitude * envelope;
            }

            AudioClip clip = AudioClip.Create($"tone_{frequency}", length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private AudioClip CreateSweep(float fromFrequency, float toFrequency, float duration, float amplitude)
        {
            int sampleRate = 44100;
            int length = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[length];
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)length;
                float frequency = Mathf.Lerp(fromFrequency, toFrequency, t);
                float envelope = Mathf.Sin(Mathf.PI * t);
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * amplitude * envelope;
            }

            AudioClip clip = AudioClip.Create("sweep", length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private AudioClip CreateMusicLoop()
        {
            int sampleRate = 44100;
            float duration = 4f;
            int length = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[length];
            float[] chord = { 220f, 277.18f, 329.63f };
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)sampleRate;
                float beat = Mathf.Repeat(t, 1f);
                float pulse = Mathf.Lerp(0.32f, 0.16f, beat);
                float sample = 0f;
                for (int tone = 0; tone < chord.Length; tone++)
                {
                    sample += Mathf.Sin(2f * Mathf.PI * chord[tone] * t) * pulse;
                }

                samples[i] = sample / chord.Length;
            }

            AudioClip clip = AudioClip.Create("music_loop", length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
