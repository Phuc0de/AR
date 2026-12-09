using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FireDrill
{
    /// <summary>Descending URP Unlit smoke plane and drifting smoke particles below it.</summary>
    public class SmokeLayer
    {
        readonly float floorY;
        readonly float standingHeight;
        readonly TuningConfig tuning;
        readonly Transform smokePlane;
        readonly List<ParticleSystem> smokeParticles = new List<ParticleSystem>();

        public float CurrentHeightAboveFloor { get; private set; }

        public SmokeLayer(
            Transform parent,
            Vector3 roomCenter,
            Vector3 forward,
            float roomLength,
            float floorY,
            float standingHeight,
            TuningConfig tuning,
            Texture2D softTexture)
        {
            this.floorY = floorY;
            this.standingHeight = standingHeight;
            this.tuning = tuning;

            float startHeight = tuning.smokeStartFactor * standingHeight;
            CurrentHeightAboveFloor = startHeight;

            smokePlane = CreateSmokePlane(parent, roomCenter, forward, roomLength, floorY + startHeight);
            CreateDriftingParticles(parent, roomCenter, forward, roomLength, floorY + startHeight * 0.85f, softTexture);
        }

        public void Update(float drillElapsedSeconds)
        {
            float factor = DrillMath.SmokeHeightFactor(
                drillElapsedSeconds,
                tuning.smokeStartFactor,
                tuning.smokeEndFactor,
                tuning.smokeDescentSeconds);

            CurrentHeightAboveFloor = factor * standingHeight;
            if (smokePlane != null)
            {
                Vector3 pos = smokePlane.position;
                pos.y = floorY + CurrentHeightAboveFloor;
                smokePlane.position = pos;
            }
        }

        public bool IsBreathingSmoke(float cameraY)
        {
            float heightAboveFloor = cameraY - floorY;
            return heightAboveFloor > CurrentHeightAboveFloor;
        }

        public void ReduceEmission(float multiplier)
        {
            for (int i = 0; i < smokeParticles.Count; i++)
            {
                var ps = smokeParticles[i];
                if (ps == null) continue;
                var emission = ps.emission;
                emission.rateOverTime = emission.rateOverTime.constant * multiplier;
            }
        }

        static Transform CreateSmokePlane(Transform parent, Vector3 center, Vector3 forward, float roomLength, float worldY)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "SmokeLayerPlane";
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(center.x, worldY, center.z);
            go.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
            float width = Mathf.Max(4f, roomLength * 1.1f);
            go.transform.localScale = new Vector3(width, 0.02f, roomLength * 1.25f);

            var col = go.GetComponent<Collider>();
            if (col != null) Object.Destroy(col);

            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                var mat = new Material(shader);
                Color smokeColor = new Color(0.32f, 0.34f, 0.37f, 0.35f);
                mat.color = smokeColor;
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", smokeColor);
                if (mat.HasProperty("_Surface"))
                {
                    mat.SetFloat("_Surface", 1f);
                    mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                    mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                    mat.SetInt("_ZWrite", 0);
                    mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    mat.renderQueue = 3000;
                }
                renderer.sharedMaterial = mat;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }

            return go.transform;
        }

        void CreateDriftingParticles(Transform parent, Vector3 center, Vector3 forward, float roomLength, float worldY, Texture2D softTexture)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            var mat = new Material(shader);
            if (softTexture != null) mat.mainTexture = softTexture;

            for (int i = -1; i <= 1; i += 2)
            {
                var go = new GameObject("SmokeDrift_" + (i < 0 ? "L" : "R"));
                go.transform.SetParent(parent, false);
                go.transform.position = new Vector3(center.x, worldY, center.z) + Vector3.Cross(Vector3.up, forward) * (i * roomLength * 0.2f);

                var ps = go.AddComponent<ParticleSystem>();
                var main = ps.main;
                main.loop = true;
                main.startLifetime = new ParticleSystem.MinMaxCurve(3.0f, 5.0f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.3f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.7f, 1.3f);
                main.startColor = new Color(0.42f, 0.44f, 0.48f, 0.25f);
                main.maxParticles = 45;
                main.simulationSpace = ParticleSystemSimulationSpace.World;

                var emission = ps.emission;
                emission.rateOverTime = 8f;

                var shape = ps.shape;
                shape.shapeType = ParticleSystemShapeType.Box;
                shape.scale = new Vector3(roomLength * 0.5f, 0.2f, roomLength * 0.7f);

                var renderer = go.GetComponent<ParticleSystemRenderer>();
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderer.sharedMaterial = mat;

                smokeParticles.Add(ps);
            }
        }
    }
}
