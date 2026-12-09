using System.Collections.Generic;
using UnityEngine;

namespace Eradication.Audio
{
    public static class ProceduralAudio
    {
        private const int SampleRate = 44100;
        private static readonly Dictionary<string, AudioClip> _cache = new();

        private static AudioClip Build(string name, float duration, System.Func<float, float> sample)
        {
            if (_cache.TryGetValue(name, out var cached) && cached != null) return cached;

            int n = Mathf.Max(1, Mathf.RoundToInt(duration * SampleRate));
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                data[i] = Mathf.Clamp(sample(t), -1f, 1f);
            }

            var clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(data, 0);
            _cache[name] = clip;
            return clip;
        }

        private static float Env(float t, float duration, float attack, float release)
        {
            float a = attack <= 0f ? 1f : Mathf.Clamp01(t / attack);
            float timeLeft = duration - t;
            float r = release <= 0f ? 1f : Mathf.Clamp01(timeLeft / release);
            return Mathf.Min(a, r);
        }

        public static AudioClip Jump() => Build("Jump", 0.18f, t =>
        {
            float freq = Mathf.Lerp(420f, 820f, Mathf.Clamp01(t / 0.12f));
            float env = Env(t, 0.18f, 0.005f, 0.14f);
            return Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.5f;
        });

        public static AudioClip Hit() => Build("Hit", 0.14f, t =>
        {
            float noise = Random.Range(-1f, 1f);
            float tone = Mathf.Sin(2f * Mathf.PI * 180f * t);
            float env = Env(t, 0.14f, 0.002f, 0.12f);
            return (noise * 0.6f + tone * 0.4f) * env * 0.7f;
        });

        public static AudioClip Pickup() => Build("Pickup", 0.22f, t =>
        {
            bool first = t < 0.11f;
            float freq = first ? 880f : 1320f;
            float localT = first ? t : t - 0.11f;
            float env = Env(localT, 0.11f, 0.004f, 0.09f);
            return Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.5f;
        });

        public static AudioClip EnemyWindUp() => Build("WindUp", 0.4f, t =>
        {
            float freq = Mathf.Lerp(220f, 340f, Mathf.Clamp01(t / 0.4f));
            float trem = 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * 14f * t);
            float env = Env(t, 0.4f, 0.02f, 0.08f);
            return Mathf.Sin(2f * Mathf.PI * freq * t) * trem * env * 0.55f;
        });

        public static AudioClip Shoot() => Build("Shoot", 0.12f, t =>
        {
            float freq = Mathf.Lerp(900f, 420f, Mathf.Clamp01(t / 0.1f));
            float env = Env(t, 0.12f, 0.002f, 0.1f);
            return Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.45f;
        });

        public static AudioClip Death() => Build("Death", 0.55f, t =>
        {
            float freq = Mathf.Lerp(300f, 70f, Mathf.Clamp01(t / 0.5f));
            float env = Env(t, 0.55f, 0.01f, 0.5f);
            float sine = Mathf.Sin(2f * Mathf.PI * freq * t);
            float square = Mathf.Sign(sine);
            return Mathf.Lerp(sine, square, 0.3f) * env * 0.55f;
        });

        public static AudioClip UIClick() => Build("UIClick", 0.05f, t =>
        {
            float env = Env(t, 0.05f, 0.001f, 0.045f);
            return Mathf.Sin(2f * Mathf.PI * 1200f * t) * env * 0.35f;
        });

        public static AudioClip Win() => Build("Win", 0.54f, t =>
        {
            float[] freqs = { 523f, 659f, 784f };
            int idx = Mathf.Clamp((int)(t / 0.18f), 0, 2);
            float localT = t - idx * 0.18f;
            float env = Env(localT, 0.18f, 0.01f, 0.14f);
            return Mathf.Sin(2f * Mathf.PI * freqs[idx] * t) * env * 0.5f;
        });

        public static AudioClip Lose() => Build("Lose", 0.6f, t =>
        {
            float[] freqs = { 392f, 330f, 262f };
            int idx = Mathf.Clamp((int)(t / 0.2f), 0, 2);
            float localT = t - idx * 0.2f;
            float env = Env(localT, 0.2f, 0.01f, 0.16f);
            return Mathf.Sin(2f * Mathf.PI * freqs[idx] * t) * env * 0.45f;
        });

        // Menu: warm, slow, safe - a sustained major pad with a gentle plucked arpeggio
        // drifting over it. Meant to feel like a quiet sanctuary between runs, in clear
        // contrast to the level theme below.
        public static AudioClip MenuMusic() => Build("MenuMusic", 8f, t =>
        {
            float pad = Mathf.Sin(2f * Mathf.PI * 220f * t) * 0.3f
                      + Mathf.Sin(2f * Mathf.PI * 277f * t) * 0.22f
                      + Mathf.Sin(2f * Mathf.PI * 330f * t) * 0.18f;
            float sway = 0.8f + 0.2f * Mathf.Sin(2f * Mathf.PI * 0.4f * t);

            float[] arpFreqs = { 440f, 554f, 659f, 880f };
            const float noteLen = 0.8f;
            int noteIdx = (int)(t / noteLen) % arpFreqs.Length;
            float noteT = t % noteLen;
            float pluckEnv = Mathf.Exp(-noteT * 3.5f) * Mathf.Clamp01(noteT / 0.01f);
            float pluck = Mathf.Sin(2f * Mathf.PI * arpFreqs[noteIdx] * t) * pluckEnv * 0.22f;

            return (pad * sway * 0.3f) + pluck;
        });

        // Level: tense and mechanical - a two-note driving bassline under a steady pad,
        // evoking the guardian machines patrolling the ruin rather than the menu's calm
        // pad. Deliberately busier and faster than MenuMusic so the two never blur into
        // each other. (No percussive click layered in - it read as an annoying tick on
        // long play sessions rather than as tension.)
        public static AudioClip LevelMusic() => Build("LevelMusic", 8f, t =>
        {
            float[] bassFreqs = { 73.4f, 73.4f, 92.5f, 73.4f }; // D2, D2, F#2, D2
            const float beatLen = 0.5f;
            int beatIdx = (int)(t / beatLen) % bassFreqs.Length;
            float beatT = t % beatLen;
            float bassGate = beatT < 0.3f ? 1f : 0f;
            float bass = Mathf.Sin(2f * Mathf.PI * bassFreqs[beatIdx] * t) * bassGate * 0.4f;

            float pad = Mathf.Sin(2f * Mathf.PI * 220f * t) * 0.14f
                      + Mathf.Sin(2f * Mathf.PI * 311f * t) * 0.12f
                      + Mathf.Sin(2f * Mathf.PI * 440f * t) * 0.1f;

            return (bass + pad) * 0.5f;
        });
    }
}
