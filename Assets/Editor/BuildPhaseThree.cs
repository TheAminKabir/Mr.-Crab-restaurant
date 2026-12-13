using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildPhaseThree
{
    public static void M4() => Build("M4");
    public static void M5() => Build("M5");
    public static void M6() => Build("M6");

    public static void All()
    {
        M4();
        M5();
        M6();
    }

    static void Build(string stage)
    {
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes=new[] { "Assets/_Game/Scenes/Restaurant.unity" },
            target=BuildTarget.StandaloneWindows64,
            locationPathName="Builds/"+stage+"/KrustyRush.exe",
            extraScriptingDefines=new[] { stage+"_DEMO","PHASE3_VALIDATION","M3_VALIDATION","M1_VALIDATION" }
        });
        Debug.Log(stage+" build: "+report.summary.result+" errors: "+report.summary.totalErrors);
        if (report.summary.result!=BuildResult.Succeeded) throw new Exception(stage+" build failed");
    }
}
