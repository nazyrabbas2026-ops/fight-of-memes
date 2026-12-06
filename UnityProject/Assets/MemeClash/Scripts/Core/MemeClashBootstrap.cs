using MemeClash.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MemeClash.Core
{
    /// <summary>
    /// Single clean bootstrapper placed in MainOctagonScene.unity.
    /// Configures crisp 2D Orthographic Top-Down Camera, EventSystem, AudioManager, Vfx2D, Arena2D,
    /// SaveManager, CombatDirector, and GameUIManager!
    /// </summary>
    public class MemeClashBootstrap : MonoBehaviour
    {
        private void Start()
        {
            Application.targetFrameRate = 60;

            // Ensure crisp 2D Orthographic Camera (matching Fight Me! Crazy Guys Clash!)
            Camera cam = Camera.main;
            if (cam == null)
            {
                var cGo = new GameObject("Main Camera");
                cam = cGo.AddComponent<Camera>();
                cGo.tag = "MainCamera";
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.orthographic = true;
            cam.orthographicSize = 8.50f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 50f;
            cam.transform.position = new Vector3(0f, -0.55f, -10f);
            cam.transform.rotation = Quaternion.identity;

            // Ensure EventSystem for uGUI touch & mouse input
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            // Core 2D Managers
            var audioGo = new GameObject("AudioManager");
            audioGo.AddComponent<AudioManager>();

            var vfxGo = new GameObject("Vfx2D");
            vfxGo.AddComponent<Vfx2D>();

            var arenaGo = new GameObject("Arena2D");
            var arena = arenaGo.AddComponent<Arena2D>();
            arena.Initialize();

            var save = new SaveManager();

            var directorGo = new GameObject("CombatDirector");
            var director = directorGo.AddComponent<CombatDirector>();
            director.Initialize(save, arena);

            var uiGo = new GameObject("GameUIManager");
            var ui = uiGo.AddComponent<GameUIManager>();
            ui.Initialize(save, director);

            // Optional automated QA Playtest mode (ONLY when launched with "-qa-test")
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "-qa-test")
                {
                    string outDir = (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                        ? args[i + 1]
                        : System.IO.Path.Combine(Application.persistentDataPath, "qa_shots");
                    var qaGo = new GameObject("QaPlaytestRunner");
                    qaGo.AddComponent<QaPlaytestRunner>().Begin(save, director, ui, outDir);
                    break;
                }
            }
        }
    }
}
