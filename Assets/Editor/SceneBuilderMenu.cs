using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

namespace FireDrill.Editor
{
    /// <summary>Creates the AR Mobile FireDrill scene and registers it in EditorBuildSettings.</summary>
    public static class SceneBuilderMenu
    {
        const string ScenePath = "Assets/Scenes/FireDrillAR.unity";

        [MenuItem("Fire Drill/Setup AR Drill Scene")]
        public static void SetupArDrillScene()
        {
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

            camGo.AddComponent<ARCameraManager>();
            camGo.AddComponent<ARCameraBackground>();

            var raycastMgr = xrOriginGo.AddComponent<ARRaycastManager>();
            var planeMgr = xrOriginGo.AddComponent<ARPlaneManager>();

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

            Debug.Log("[FireDrill] Created and enabled scene: " + ScenePath);
        }
    }
}
