using UnityEngine;
using UnityEngine.Rendering;

namespace FireDrill
{
    /// <summary>Manages fire hazard spread, re-armable contact zone, core burn check, and procedural flame particles.</summary>
    public class FireHazard
    {
        readonly Vector3 center;
        readonly float startRadius;
        readonly float endRadius;
        readonly float spreadSeconds;
        readonly float coreRadius;
        readonly float rearmMargin;
        readonly Transform visualRing;
        readonly ParticleSystem flameParticles;

        bool armed = true;

        public float CurrentRadius { get; private set; }
        public Vector3 Center => center;

        public void ReduceEmission(float multiplier)
        {
            if (flameParticles == null) return;
            var emission = flameParticles.emission;
            emission.rateOverTime = emission.rateOverTime.constant * multiplier;
        }

        public FireHazard(
            Vector3 center,
            float radiusScale,
            TuningConfig tuning,
            Transform visualRing,
            ParticleSystem flameParticles)
        {
            this.center = center;
            startRadius = tuning.fireRadiusStart * radiusScale;
            endRadius = tuning.fireRadiusEnd * radiusScale;
            spreadSeconds = tuning.fireSpreadSeconds;
            coreRadius = tuning.fireCoreRadius * radiusScale;
            rearmMargin = tuning.hazardRearmMargin;
            this.visualRing = visualRing;
            this.flameParticles = flameParticles;

            CurrentRadius = startRadius;
            ApplyScale();
        }

        public void UpdateSpread(float drillElapsedSeconds)
        {
            float alpha = spreadSeconds > 0f ? Mathf.Clamp01(drillElapsedSeconds / spreadSeconds) : 1f;
            CurrentRadius = Mathf.Lerp(startRadius, endRadius, alpha);
            ApplyScale();
        }

        public bool CheckLearner(Vector3 cameraPosition, out bool burnedInCore, out bool enteredHazardZone)
        {
            float dist = DrillMath.HorizontalDistance(cameraPosition, center);
            burnedInCore = dist < coreRadius;
            enteredHazardZone = false;

            if (armed && dist < CurrentRadius)
            {
                armed = false;
                enteredHazardZone = true;
            }
            else if (!armed && dist > CurrentRadius + rearmMargin)
            {
                armed = true;
            }

            return burnedInCore || enteredHazardZone;
        }

        void ApplyScale()
        {
            if (visualRing != null)
            {
                float d = CurrentRadius * 2f;
                visualRing.localScale = new Vector3(d, 0.02f, d);
            }

            if (flameParticles != null)
            {
                var shape = flameParticles.shape;
                shape.radius = Mathf.Max(0.25f, CurrentRadius * 0.45f);
            }
        }

        public static ParticleSystem CreateProceduralFireParticles(Transform parent, Vector3 position, Texture2D softTexture)
        {
            var go = new GameObject("FireParticles");
            go.transform.SetParent(parent, false);
            go.transform.position = position + Vector3.up * 0.08f;

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.1f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 1.1f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.55f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.45f, 0.08f, 0.9f), new Color(1f, 0.85f, 0.15f, 0.85f));
            main.maxParticles = 80;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = 40f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.45f;
            shape.rotation = new Vector3(-90f, 0f, 0f);

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            var mat = new Material(shader);
            if (softTexture != null) mat.mainTexture = softTexture;
            renderer.sharedMaterial = mat;

            return ps;
        }
    }
}
