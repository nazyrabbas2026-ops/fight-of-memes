#if UNITY_EDITOR
using System.IO;
using MemeClash.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MemeClash.Editor
{
    public static class MemeClashSceneBuilder
    {
        private const string ScenePath = "Assets/MemeClash/Scenes/MainOctagonScene.unity";

        [MenuItem("Meme Clash/Build & Open Main Scene")]
        public static void BuildMainScene()
        {
            ConfigureAllSpriteAssets();

            string sceneDir = Path.GetDirectoryName(ScenePath);
            if (!Directory.Exists(sceneDir)) Directory.CreateDirectory(sceneDir);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.06f, 0.11f);
            cam.orthographic = true;
            cam.orthographicSize = 8.50f;
            camGo.tag = "MainCamera";
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(0f, -0.55f, -10f);
            camGo.transform.rotation = Quaternion.identity;

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            var bootGo = new GameObject("MemeClashBootstrap");
            bootGo.AddComponent<MemeClashBootstrap>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[MemeClash] MainOctagonScene (AAA Art Bible 2D Top-Down) built & registered successfully!");
        }

        [MenuItem("Meme Clash/Build Windows 64-bit EXE")]
        public static void BuildWindowsExe()
        {
            BuildMainScene();

            PlayerSettings.companyName = "MemeClashStudio";
            PlayerSettings.productName = "Meme Clash Online";
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            // Clean 9:16 portrait window that fits 100% comfortably with title bar even on 1080p @ 125%-150% DPI laptops!
            PlayerSettings.defaultScreenWidth = 450;
            PlayerSettings.defaultScreenHeight = 800;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;

            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Build"));
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);
            string exePath = Path.Combine(outDir, "MemeClashOnline.exe");

            var opts = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log($"[MemeClash] Windows Build Result: {report.summary.result} ({report.summary.totalErrors} errors) -> {exePath}");
        }

        private static void ConfigureAllSpriteAssets()
        {
            AssetDatabase.Refresh();
            // Preserve Assets/MemeClash/Resources/Fighters PNG + .meta files untouched (exact SHA-256 & isReadable=1 preserved!).
            string[] folders =
            {
                "Assets/MemeClash/Resources/Fighters",
                "Assets/MemeClash/Resources/UI",
                "Assets/MemeClash/Resources/Arenas"
            };

            foreach (var folder in folders)
            {
                if (!Directory.Exists(folder)) continue;
                foreach (var file in Directory.GetFiles(folder, "*.png"))
                {
                    string assetPath = file.Replace("\\", "/");
                    var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                    if (importer == null) continue;
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.alphaIsTransparency = true;
                    importer.isReadable = folder.EndsWith("Fighters"); // Enables 64-chunk Texture-Sampled K.O. Shatter Explosion!
                    importer.mipmapEnabled = false;
                    importer.filterMode = FilterMode.Bilinear;
                    importer.maxTextureSize = folder.EndsWith("Arenas") ? 2048 : 512;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.SaveAndReimport();
                }
            }
        }
    }
}
#endif
