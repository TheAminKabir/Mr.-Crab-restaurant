using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildPhaseOne
{
    const string ScenePath = "Assets/_Game/Scenes/Restaurant.unity";

    public static void Build()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var component in root.GetComponentsInChildren<Component>(true))
                if (!component) throw new Exception("Missing script in " + root.name);
            foreach (var sprite in root.GetComponentsInChildren<SpriteRenderer>(true))
                if (!sprite.sprite) throw new Exception("Missing sprite on " + sprite.name);
        }

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            target = BuildTarget.StandaloneWindows64,
            locationPathName = "Builds/M1/KrustyRush.exe",
            extraScriptingDefines = new[] { "M1_VALIDATION" }
        });
        Debug.Log("M1 build: " + report.summary.result + ", errors: " + report.summary.totalErrors);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Build failed");
    }
}
