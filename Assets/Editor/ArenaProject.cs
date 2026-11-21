using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FightOfMemes.Editor
{
    public static class ArenaProject
    {
        private const string ScenePath = "Assets/Scenes/Arena.unity";

        public static void CreateScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Arena kamerası", typeof(Camera), typeof(AudioListener));
            Camera cameraComponent = camera.GetComponent<Camera>();
            cameraComponent.clearFlags = CameraClearFlags.SolidColor;
            cameraComponent.backgroundColor = new Color32(7, 9, 13, 255);
            cameraComponent.orthographic = true;
            cameraComponent.cullingMask = 0;
            new GameObject("Fight of Memes", typeof(ArenaDemo));

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new InvalidOperationException("Arena sahnesi kaydedilemedi.");

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            PlayerSettings.productName = "Fight of Memes";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.defaultScreenWidth = 540;
            PlayerSettings.defaultScreenHeight = 960;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.runInBackground = true;
            AssetDatabase.SaveAssets();
        }

        public static void BuildWindows()
        {
            string output = Environment.GetEnvironmentVariable("FIGHT_OF_MEMES_BUILD");
            if (string.IsNullOrWhiteSpace(output))
                throw new InvalidOperationException("FIGHT_OF_MEMES_BUILD ayarlanmalı.");

            Directory.CreateDirectory(output);
            var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, Path.Combine(output, "FightOfMemes.exe"),
                BuildTarget.StandaloneWindows64, BuildOptions.None);
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Windows derlemesi başarısız: {report.summary.result}");
        }
    }
}
