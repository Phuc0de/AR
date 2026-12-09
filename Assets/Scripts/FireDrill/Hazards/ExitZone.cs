using UnityEngine;
using UnityEngine.Rendering;

namespace FireDrill
{
    /// <summary>Tracks Door B entry and the 3-second assembly point hold with a visual progress ring.</summary>
    public class ExitZone
    {
        readonly Vector3 doorBPosition;
        readonly float doorBRadius;
        readonly Vector3 assemblyPosition;
        readonly float assemblyRadius;
        readonly float holdRequiredSeconds;
        readonly Transform progressRing;

        float holdTimer;

        public bool ReachedDoorB { get; private set; }
        public float HoldProgress => holdRequiredSeconds > 0f ? Mathf.Clamp01(holdTimer / holdRequiredSeconds) : 1f;

        public ExitZone(
            Vector3 doorBPosition,
            float doorBBaseRadius,
            Vector3 assemblyPosition,
            float assemblyBaseRadius,
            float radiusScale,
            float holdRequiredSeconds,
            Transform progressRing)
        {
            this.doorBPosition = doorBPosition;
            doorBRadius = doorBBaseRadius * radiusScale;
            this.assemblyPosition = assemblyPosition;
            assemblyRadius = assemblyBaseRadius * radiusScale;
            this.holdRequiredSeconds = holdRequiredSeconds;
            this.progressRing = progressRing;
            UpdateProgressVisual(0f);
        }

        public bool Update(Vector3 cameraPosition, float dt, out bool justReachedDoorB, out bool completedAssembly)
        {
            justReachedDoorB = false;
            completedAssembly = false;

            if (!ReachedDoorB && DrillMath.HorizontalDistance(cameraPosition, doorBPosition) <= doorBRadius)
            {
                ReachedDoorB = true;
                justReachedDoorB = true;
            }

            float distAssembly = DrillMath.HorizontalDistance(cameraPosition, assemblyPosition);
            bool insideAssembly = distAssembly <= assemblyRadius;

            if (insideAssembly)
            {
                holdTimer += dt;
                if (holdTimer >= holdRequiredSeconds)
                {
                    holdTimer = holdRequiredSeconds;
                    completedAssembly = true;
                }
            }
            else
            {
                holdTimer = 0f;
            }

            UpdateProgressVisual(HoldProgress);
            return insideAssembly;
        }

        void UpdateProgressVisual(float progress)
        {
            if (progressRing == null) return;
            float maxDiameter = assemblyRadius * 2f;
            float diameter = Mathf.Max(0.05f, maxDiameter * progress);
            progressRing.localScale = new Vector3(diameter, 0.025f, diameter);
            progressRing.gameObject.SetActive(progress > 0.01f);
        }

        public static Transform CreateProgressRing(Transform parent, Vector3 assemblyPosition)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "AssemblyProgressRing";
            go.transform.SetParent(parent, false);
            go.transform.position = assemblyPosition + Vector3.up * 0.025f;
            go.transform.localScale = new Vector3(0.05f, 0.025f, 0.05f);

            var col = go.GetComponent<Collider>();
            if (col != null) Object.Destroy(col);

            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                var mat = new Material(shader);
                Color c = new Color(0.95f, 0.95f, 0.25f);
                mat.color = c;
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
                if (mat.HasProperty("_EmissionColor"))
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", c * 1.5f);
                }
                renderer.sharedMaterial = mat;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }

            go.SetActive(false);
            return go.transform;
        }
    }
}
