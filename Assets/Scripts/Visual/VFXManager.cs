using UnityEngine;
using Eradication.Core;

namespace Eradication.Visual
{
    /// <summary>
    /// Juice pass particles: every effect is a reconfigured instance drawn from a small pool of
    /// generic burst ParticleSystems (same "build it at runtime, no imported assets" approach as
    /// ProceduralAudio/AudioManager use for sound). Self-wires to GameEvents.LevelCompleted for the
    /// win burst; every other event is called directly from the script that already knows it happened
    /// (PlayerHealth, EnemyHealth, Pickup, PlayerController2D), same pattern AudioManager uses.
    /// </summary>
    public class VFXManager : MonoBehaviour
    {
        public static VFXManager Instance { get; private set; }

        private const int PoolSize = 8;
        private ParticleSystem[] _pool;
        private int _index;
        private static Material _sharedMaterial;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _sharedMaterial = BuildParticleMaterial();
            _pool = new ParticleSystem[PoolSize];
            for (int i = 0; i < PoolSize; i++)
                _pool[i] = BuildBurstSystem($"VFX_{i}");

            GameEvents.LevelCompleted += PlayWinAtPlayer;
        }

        private void OnDestroy()
        {
            if (Instance == this) GameEvents.LevelCompleted -= PlayWinAtPlayer;
        }

        private static Material BuildParticleMaterial()
        {
            // URP projects have no "Default-Particle.mat" built-in resource (that's a
            // Built-In Render Pipeline asset), so GetBuiltinResource always fails here and
            // logs a pair of engine errors before returning null. Go straight to a URP shader.
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit")
                      ?? Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")
                      ?? Shader.Find("Sprites/Default")
                      ?? Shader.Find("Particles/Standard Unlit");
            return shader != null ? new Material(shader) : null;
        }

        private ParticleSystem BuildBurstSystem(string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform);

            var ps = go.AddComponent<ParticleSystem>();
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            if (_sharedMaterial != null) renderer.sharedMaterial = _sharedMaterial;
            renderer.sortingOrder = 100;
            renderer.alignment = ParticleSystemRenderSpace.View;

            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.stopAction = ParticleSystemStopAction.None;

            var emission = ps.emission;
            emission.rateOverTime = 0f;

            ps.Stop();
            return ps;
        }

        private ParticleSystem Next()
        {
            var ps = _pool[_index];
            _index = (_index + 1) % _pool.Length;
            return ps;
        }

        private static void Configure(ParticleSystem ps, Color color, float startSpeed, float startLifetime,
            float startSize, int burstCount, float gravity = 0f)
        {
            var main = ps.main;
            main.startColor = color;
            main.startSpeed = new ParticleSystem.MinMaxCurve(startSpeed * 0.5f, startSpeed);
            main.startLifetime = startLifetime;
            main.startSize = new ParticleSystem.MinMaxCurve(startSize * 0.6f, startSize);
            main.gravityModifier = gravity;
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 360f * Mathf.Deg2Rad);

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.05f;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)burstCount) });

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
        }

        private void Fire(Vector3 pos, Color color, float startSpeed, float startLifetime, float startSize,
            int burstCount, float gravity = 0f)
        {
            var ps = Next();
            Configure(ps, color, startSpeed, startLifetime, startSize, burstCount, gravity);
            ps.transform.position = pos;
            ps.Play();
        }

        public void PlayHit(Vector3 pos) => Fire(pos, new Color(1f, 0.85f, 0.3f), 2.5f, 0.3f, 0.16f, 10);
        public void PlayPickup(Vector3 pos) => Fire(pos, new Color(1f, 0.55f, 0.1f), 1.8f, 0.5f, 0.14f, 14);
        public void PlayDeath(Vector3 pos) => Fire(pos, new Color(0.85f, 0.15f, 0.12f), 3f, 0.6f, 0.2f, 18, 1.4f);
        public void PlayLand(Vector3 pos) => Fire(pos, new Color(0.75f, 0.7f, 0.55f), 1.1f, 0.3f, 0.13f, 7);
        public void PlayWin(Vector3 pos) => Fire(pos, new Color(1f, 0.9f, 0.4f), 3.3f, 0.9f, 0.2f, 30);

        private void PlayWinAtPlayer()
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            PlayWin(p != null ? p.transform.position : Vector3.zero);
        }
    }
}
