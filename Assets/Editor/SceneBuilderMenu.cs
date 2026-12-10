using System.IO;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace FireDrill.Editor
{
    /// <summary>Creates URP AR assets, ARPlane visualizer prefab, and the AR Mobile FireDrill scene.</summary>
    public static class SceneBuilderMenu
    {
        const string ScenePath = "Assets/Scenes/FireDrillAR.unity";
        const string SettingsDir = "Assets/Settings";
        const string RendererPath = SettingsDir + "/AR_Mobile_Renderer.asset";
        const string PipelinePath = SettingsDir + "/AR_Mobile_RPAsset.asset";
        const string PlanePrefabPath = "Assets/Prefabs/ARPlaneVisualizer.prefab";
        const string PlaneMatPath = "Assets/Materials/ARPlaneMat.mat";

        [MenuItem("Fire Drill/Setup AR Drill Scene")]
        public static void SetupArDrillScene()
        {
            SetupUrpForAr();
            GameObject planePrefab = CreateOrLoadPlanePrefab();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.None;
            light.intensity = 1.0f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var arSessionGo = new GameObject("AR Session");
            arSessionGo.AddComponent<ARSession>();
            arSessionGo.AddComponent<ARInputManager>();

            var xrOriginGo = new GameObject("XR Origin");
            var xrOrigin = xrOriginGo.AddComponent<XROrigin>();
            var cameraOffset = new GameObject("Camera Offset");
            cameraOffset.transform.SetParent(xrOriginGo.transform, false);
            xrOrigin.CameraFloorOffsetObject = cameraOffset;

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(cameraOffset.transform, false);
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 100f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            xrOrigin.Camera = cam;

            camGo.AddComponent<UniversalAdditionalCameraData>();
            camGo.AddComponent<ARCameraManager>();
            camGo.AddComponent<ARCameraBackground>();

            var tpd = camGo.AddComponent<TrackedPoseDriver>();
            var posAction = new InputAction("Position", InputActionType.Value, expectedControlType: "Vector3");
            posAction.AddBinding("<XRHMD>/centerEyePosition");
            posAction.AddBinding("<HandheldARInputDevice>/devicePosition");
            tpd.positionInput = new InputActionProperty(posAction);

            var rotAction = new InputAction("Rotation", InputActionType.Value, expectedControlType: "Quaternion");
            rotAction.AddBinding("<XRHMD>/centerEyeRotation");
            rotAction.AddBinding("<HandheldARInputDevice>/deviceRotation");
            tpd.rotationInput = new InputActionProperty(rotAction);

            var raycastMgr = xrOriginGo.AddComponent<ARRaycastManager>();
            var planeMgr = xrOriginGo.AddComponent<ARPlaneManager>();
            planeMgr.requestedDetectionMode = PlaneDetectionMode.Horizontal;
            planeMgr.planePrefab = planePrefab;

            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<InputSystemUIInputModule>();

            var drillGo = new GameObject("FireDrillManager");
            var manager = drillGo.AddComponent<DrillManager>();
            manager.arCamera = cam;
            manager.raycastManager = raycastMgr;
            manager.planeManager = planeMgr;
            manager.scenariosJsonAsset = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Data/scenarios.json");

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            AssetDatabase.SaveAssets();

            Debug.Log("[FireDrill] Created URP AR assets, ARPlaneVisualizer prefab, and scene: " + ScenePath);
        }

        static void SetupUrpForAr()
        {
            Directory.CreateDirectory(SettingsDir);

            var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, RendererPath);
            }

            bool hasArFeature = false;
            if (rendererData.rendererFeatures != null)
            {
                foreach (var f in rendererData.rendererFeatures)
                {
                    if (f is ARBackgroundRendererFeature)
                    {
                        hasArFeature = true;
                        break;
                    }
                }
            }

            if (!hasArFeature)
            {
                var arFeature = ScriptableObject.CreateInstance<ARBackgroundRendererFeature>();
                arFeature.name = "ARBackgroundRendererFeature";
                AssetDatabase.AddObjectToAsset(arFeature, rendererData);
                rendererData.rendererFeatures.Add(arFeature);
                rendererData.SetDirty();
                EditorUtility.SetDirty(rendererData);
            }

            var rpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (rpAsset == null)
            {
                rpAsset = UniversalRenderPipelineAsset.Create(rendererData);
                AssetDatabase.CreateAsset(rpAsset, PipelinePath);
            }

            rpAsset.supportsHDR = false;
            rpAsset.msaaSampleCount = 1;
            rpAsset.renderScale = 1.0f;
            rpAsset.shadowDistance = 0f;

            var so = new SerializedObject(rpAsset);
            var mainShadows = so.FindProperty("m_MainLightShadowsSupported");
            if (mainShadows != null) mainShadows.boolValue = false;
            var addShadows = so.FindProperty("m_AdditionalLightShadowsSupported");
            if (addShadows != null) addShadows.boolValue = false;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(rpAsset);

            GraphicsSettings.defaultRenderPipeline = rpAsset;
            QualitySettings.renderPipeline = rpAsset;

            AssetDatabase.SaveAssets();
        }

        static GameObject CreateOrLoadPlanePrefab()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PlanePrefabPath);
            if (existing != null) return existing;

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Sprites/Default");

            var mat = AssetDatabase.LoadAssetAtPath<Material>(PlaneMatPath);
            if (mat == null)
            {
                mat = new Material(shader);
                Color c = new Color(0.2f, 0.85f, 1.0f, 0.25f);
                mat.color = c;
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
                if (mat.HasProperty("_Surface"))
                {
                    mat.SetFloat("_Surface", 1f);
                    mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                    mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                    mat.SetInt("_ZWrite", 0);
                    mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    mat.renderQueue = 3000;
                }
                AssetDatabase.CreateAsset(mat, PlaneMatPath);
            }

            var go = new GameObject("ARPlaneVisualizer");
            go.AddComponent<ARPlane>();
            go.AddComponent<ARPlaneMeshVisualizer>();
            go.AddComponent<MeshFilter>();
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, PlanePrefabPath);
            Object.DestroyImmediate(go);
            return prefab;
        }
    }
}
