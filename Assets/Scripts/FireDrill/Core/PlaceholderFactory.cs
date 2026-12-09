using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FireDrill
{
    /// <summary>Creates lightweight primitive placeholders when optional prefabs are not assigned.</summary>
    public class PlaceholderFactory : MonoBehaviour
    {
        [Header("Optional Prefabs")]
        public GameObject firePrefab;
        public GameObject smokePrefab;
        public GameObject exitSignPrefab;
        public GameObject extinguisherPrefab;

        readonly Dictionary<string, Material> materialCache = new Dictionary<string, Material>();
        Shader urpLitShader;
        Texture2D softParticleTexture;

        public Texture2D GetSoftParticleTexture()
        {
            if (softParticleTexture != null) return softParticleTexture;

            const int size = 64;
            softParticleTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - center) / center;
                    float dy = (y - center) / center;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(1f - dist);
                    alpha *= alpha;
                    softParticleTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            softParticleTexture.Apply(false, true);
            return softParticleTexture;
        }

        Material GetMaterial(string key, Color color, bool emissive = false)
        {
            if (materialCache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            if (urpLitShader == null)
            {
                urpLitShader = Shader.Find("Universal Render Pipeline/Lit");
                if (urpLitShader == null)
                {
                    urpLitShader = Shader.Find("Sprites/Default");
                }
            }

            var mat = new Material(urpLitShader);
            mat.color = color;
            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", color);
            }
            if (emissive && mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 1.6f);
            }

            materialCache[key] = mat;
            return mat;
        }

        static GameObject CreatePrimitiveNoCollider(PrimitiveType type, string objectName, Transform parent, Vector3 position, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = objectName;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = scale;

            var col = go.GetComponent<Collider>();
            if (col != null)
            {
                Destroy(col);
            }

            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = mat;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }

            return go;
        }

        public GameObject CreateCalibrationMarker(string markerName, Vector3 position, Color color, Transform parent)
        {
            return CreatePrimitiveNoCollider(
                PrimitiveType.Cylinder,
                markerName,
                parent,
                position + Vector3.up * 0.015f,
                new Vector3(0.22f, 0.015f, 0.22f),
                GetMaterial("marker_" + ColorUtility.ToHtmlStringRGBA(color), color, true));
        }

        public GameObject SpawnScenarioItem(
            ScenarioItemData item,
            Vector3 worldPos,
            Vector3 forward,
            float radiusScale,
            Transform parent)
        {
            float scaledRadius = item.radius * radiusScale;
            Quaternion facing = Quaternion.LookRotation(forward, Vector3.up);

            switch (item.kind)
            {
                case "Bag":
                    return CreatePrimitiveNoCollider(
                        PrimitiveType.Cube,
                        item.id,
                        parent,
                        worldPos + Vector3.up * 0.16f,
                        new Vector3(0.35f, 0.32f, 0.24f),
                        GetMaterial("bag", new Color(0.55f, 0.35f, 0.15f)));

                case "Desk":
                {
                    var desk = CreatePrimitiveNoCollider(
                        PrimitiveType.Cube,
                        item.id,
                        parent,
                        worldPos + Vector3.up * 0.38f,
                        new Vector3(0.95f, 0.75f, 0.55f),
                        GetMaterial("desk", new Color(0.62f, 0.48f, 0.32f)));
                    desk.transform.rotation = facing;
                    return desk;
                }

                case "Fire":
                    if (firePrefab != null)
                    {
                        var customFire = Instantiate(firePrefab, worldPos, facing, parent);
                        customFire.name = item.id;
                        return customFire;
                    }
                    return CreatePrimitiveNoCollider(
                        PrimitiveType.Cylinder,
                        item.id,
                        parent,
                        worldPos + Vector3.up * 0.02f,
                        new Vector3(scaledRadius * 2f, 0.02f, scaledRadius * 2f),
                        GetMaterial("fire_zone", new Color(1.0f, 0.32f, 0.08f), true));

                case "SmokeSource":
                    if (smokePrefab != null)
                    {
                        var customSmoke = Instantiate(smokePrefab, worldPos, facing, parent);
                        customSmoke.name = item.id;
                        return customSmoke;
                    }
                    return CreatePrimitiveNoCollider(
                        PrimitiveType.Sphere,
                        item.id,
                        parent,
                        worldPos + Vector3.up * 1.1f,
                        new Vector3(0.45f, 0.45f, 0.45f),
                        GetMaterial("smoke_src", new Color(0.45f, 0.45f, 0.48f)));

                case "Exit":
                {
                    if (exitSignPrefab != null)
                    {
                        var customExit = Instantiate(exitSignPrefab, worldPos, facing, parent);
                        customExit.name = item.id;
                        return customExit;
                    }

                    var root = new GameObject(item.id);
                    root.transform.SetParent(parent, false);
                    root.transform.position = worldPos;
                    root.transform.rotation = facing;

                    var frameMat = GetMaterial("exit_frame", new Color(0.15f, 0.85f, 0.35f), true);
                    CreatePrimitiveNoCollider(PrimitiveType.Cube, "LeftPost", root.transform, worldPos + root.transform.right * -0.55f + Vector3.up * 1.0f, new Vector3(0.10f, 2.0f, 0.10f), frameMat);
                    CreatePrimitiveNoCollider(PrimitiveType.Cube, "RightPost", root.transform, worldPos + root.transform.right * 0.55f + Vector3.up * 1.0f, new Vector3(0.10f, 2.0f, 0.10f), frameMat);
                    CreatePrimitiveNoCollider(PrimitiveType.Cube, "Header", root.transform, worldPos + Vector3.up * 2.05f, new Vector3(1.20f, 0.25f, 0.12f), frameMat);

                    var signGo = new GameObject("ExitSignText");
                    signGo.transform.SetParent(root.transform, false);
                    signGo.transform.localPosition = new Vector3(0f, 2.05f, -0.08f);
                    var textMesh = signGo.AddComponent<TextMesh>();
                    textMesh.text = "EXIT";
                    textMesh.fontSize = 48;
                    textMesh.characterSize = 0.045f;
                    textMesh.anchor = TextAnchor.MiddleCenter;
                    textMesh.alignment = TextAlignment.Center;
                    textMesh.color = new Color(0.2f, 1.0f, 0.45f);
                    return root;
                }

                case "AssemblyPoint":
                    return CreatePrimitiveNoCollider(
                        PrimitiveType.Cylinder,
                        item.id,
                        parent,
                        worldPos + Vector3.up * 0.015f,
                        new Vector3(scaledRadius * 2f, 0.015f, scaledRadius * 2f),
                        GetMaterial("assembly_circle", new Color(0.15f, 0.9f, 0.35f), true));

                default:
                    return CreatePrimitiveNoCollider(
                        PrimitiveType.Cube,
                        item.id,
                        parent,
                        worldPos + Vector3.up * 0.25f,
                        Vector3.one * 0.4f,
                        GetMaterial("default_item", Color.gray));
            }
        }
    }
}
