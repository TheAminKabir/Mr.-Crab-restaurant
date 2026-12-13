using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildPhaseTwo
{
    public static void M2() => Build("M2");
    public static void M3() => Build("M3");

    static void Build(string stage)
    {
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { "Assets/_Game/Scenes/Restaurant.unity" },
            target = BuildTarget.StandaloneWindows64,
            locationPathName = "Builds/"+stage+"/KrustyRush.exe",
            extraScriptingDefines = new[] { stage+"_VALIDATION", "M1_VALIDATION" }
        });
        Debug.Log(stage+" build: "+report.summary.result+" errors: "+report.summary.totalErrors);
        if (report.summary.result != BuildResult.Succeeded) throw new System.Exception("Build failed");
    }
}
