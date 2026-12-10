using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace FireDrill.Editor
{
    /// <summary>Editor menu commands to configure Android IL2CPP/ARM64/GLES3 settings and build Builds/FireDrill.apk.</summary>
    public static class AndroidBuildMenu
    {
        static readonly string[] RequiredShaders =
        {
            "Universal Render Pipeline/Lit",
            "Sprites/Default"
        };

        [MenuItem("Fire Drill/Android/Apply build settings")]
        public static void ApplyBuildSettings()
        {
            var androidTarget = NamedBuildTarget.Android;

            PlayerSettings.SetScriptingBackend(androidTarget, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            // Unity 6000.6 requires minimum API level 26 (Android 8.0) or higher.
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;

            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.Android.optimizedFramePacing = true;
            PlayerSettings.SetApplicationIdentifier(androidTarget, "com.firedrill.ar");
            PlayerSettings.productName = "Fire & Emergency Safety Drill";

            EnsureAlwaysIncludedShaders();

            AssetDatabase.SaveAssets();
            Debug.Log("[FireDrill] Applied Android build settings (IL2CPP, ARM64, API 26, OpenGLES3, Portrait, Frame Pacing, com.firedrill.ar, AlwaysIncludedShaders).");
        }

        [MenuItem("Fire Drill/Android/Build APK")]
        public static void BuildApk()
        {
            var enabledScenes = new List<string>();
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                {
                    enabledScenes.Add(scene.path);
                }
            }

            if (enabledScenes.Count == 0)
            {
                throw new BuildFailedException("[FireDrill] No enabled scenes in EditorBuildSettings. Run 'Fire Drill/Setup AR Drill Scene' first.");
            }

            Directory.CreateDirectory("Builds");
            var options = new BuildPlayerOptions
            {
                scenes = enabledScenes.ToArray(),
                locationPathName = "Builds/FireDrill.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[FireDrill] APK built: Builds/FireDrill.apk ({report.summary.totalSize} bytes)");
            }
            else
            {
                throw new BuildFailedException($"[FireDrill] APK build failed: {report.summary.result}");
            }
        }

        public static void BuildApkForBatchmode()
        {
            ApplyBuildSettings();
            BuildApk();
        }

        static void EnsureAlwaysIncludedShaders()
        {
            var graphicsSettings = AssetDatabase.LoadAssetAtPath<GraphicsSettings>("ProjectSettings/GraphicsSettings.asset");
            if (graphicsSettings == null) return;

            var serialized = new SerializedObject(graphicsSettings);
            var prop = serialized.FindProperty("m_AlwaysIncludedShaders");
            if (prop == null || !prop.isArray) return;

            foreach (string shaderName in RequiredShaders)
            {
                Shader shader = Shader.Find(shaderName);
                if (shader == null)
                {
                    Debug.LogWarning($"[FireDrill] Could not find shader '{shaderName}' to add to Always Included Shaders.");
                    continue;
                }

                bool exists = false;
                for (int i = 0; i < prop.arraySize; i++)
                {
                    if (prop.GetArrayElementAtIndex(i).objectReferenceValue == shader)
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    int idx = prop.arraySize;
                    prop.InsertArrayElementAtIndex(idx);
                    prop.GetArrayElementAtIndex(idx).objectReferenceValue = shader;
                }
            }

            serialized.ApplyModifiedProperties();
        }
    }
}
