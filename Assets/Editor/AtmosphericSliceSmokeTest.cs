#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AtmosphericSliceSmokeTest
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private static bool completed;
    private static double enteredPlayModeAt;
    private static int runtimeErrorCount;
    private static string firstRuntimeError;

    public static void Run()
    {
        completed = false;
        runtimeErrorCount = 0;
        firstRuntimeError = null;
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Application.logMessageReceived += CaptureRuntimeLog;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        EditorApplication.isPlaying = true;
    }

    private static void CaptureRuntimeLog(string condition, string stackTrace, LogType type)
    {
        if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;

        runtimeErrorCount++;
        if (string.IsNullOrEmpty(firstRuntimeError)) firstRuntimeError = condition;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode) return;

        enteredPlayModeAt = EditorApplication.timeSinceStartup;
        EditorApplication.update += VerifyRuntime;
    }

    private static void VerifyRuntime()
    {
        if (completed || EditorApplication.timeSinceStartup - enteredPlayModeAt < 1.2d) return;

        completed = true;
        EditorApplication.update -= VerifyRuntime;
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        Application.logMessageReceived -= CaptureRuntimeLog;

        var runtimeRoot = GameObject.Find("AtmosphericPlatformerRuntime");
        var player = Object.FindFirstObjectByType<PlayerController2D>();
        var camera = Object.FindFirstObjectByType<AtmosphericCamera>();
        var hazards = Object.FindObjectsByType<Hazard2D>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        var dust = Object.FindObjectsByType<AtmosphericDrift>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        var playerInBounds = player != null && player.transform.position.y > -3.5f && player.transform.position.y < 4f;
        var presentationReady = player != null && player.presentation != null && player.presentation.rig != null && player.presentation.head != null && player.presentation.frontLeg != null;
        var compositionReady = camera != null && camera.framingOffset > 1.5f;
        var passed = runtimeRoot != null && player != null && camera != null && camera.target == player.transform && hazards.Length >= 2 && dust.Length >= 20 && playerInBounds && presentationReady && compositionReady && runtimeErrorCount == 0;

        if (passed)
        {
            Debug.Log($"Atmospheric slice smoke test passed: hazards={hazards.Length}, driftingObjects={dust.Length}, player=({player.transform.position.x:F2},{player.transform.position.y:F2}), cameraX={camera.transform.position.x:F2}, framingOffset={camera.framingOffset:F2}.");
        }
        else
        {
            Debug.LogError($"Atmospheric slice smoke test failed: root={runtimeRoot != null}, player={player != null}, cameraTarget={(camera != null && camera.target == player?.transform)}, hazards={hazards.Length}, drift={dust.Length}, playerInBounds={playerInBounds}, presentationReady={presentationReady}, compositionReady={compositionReady}, runtimeErrors={runtimeErrorCount}, firstRuntimeError={firstRuntimeError}.");
        }

        EditorApplication.isPlaying = false;
        EditorApplication.delayCall += () => EditorApplication.Exit(passed ? 0 : 1);
    }
}
#endif
