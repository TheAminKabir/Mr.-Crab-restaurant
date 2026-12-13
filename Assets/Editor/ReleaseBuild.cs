using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ReleaseBuild
{
    const string Menu="Assets/_Game/Scenes/MainMenu.unity";
    const string Room="Assets/_Game/Scenes/Restaurant.unity";
    const string Pending="KrustyRush.AndroidRequested";
    const string Icon="Assets/_Game/Art/Harbor/GameIcon.png";

    static string[] Scenes(bool startInRoom) => startInRoom ? new[]{Room,Menu} : new[]{Menu,Room};

    public static void Configure()
    {
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Menu,true),new EditorBuildSettingsScene(Room,true)};
        PlayerSettings.productName="Krusty Rush";
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>(Icon);
        if (!icon) throw new BuildFailedException("Missing app icon: "+Icon);
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{icon},IconKind.Application);
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.amin.krustyrush");
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToLandscapeLeft=true;
        PlayerSettings.allowedAutorotateToLandscapeRight=true;
        PlayerSettings.allowedAutorotateToPortrait=false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        EditorUserBuildSettings.buildAppBundle=false;
        EditorUserBuildSettings.exportAsGoogleAndroidProject=false;
        PlayerSettings.Android.buildApkPerCpuArchitecture=false;
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Krusty Rush/Check Android")]
    public static void CheckAndroid()
    {
        bool module=BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android);
        string root=Path.Combine(EditorApplication.applicationContentsPath,"PlaybackEngines","AndroidPlayer");
        var message="Android Build Support  "+(module?"OK":"Missing");
        foreach (string file in new[]{"OpenJDK/bin/java.exe","SDK/platform-tools/adb.exe","NDK/source.properties","NDK/toolchains/llvm/prebuilt/windows-x86_64/bin/clang.exe"})
            message+="\n"+file+"  "+(File.Exists(Path.Combine(root,file))?"OK":"Check external tools");
        foreach(string sub in new[]{"platforms","build-tools"})
        {
            string path=Path.Combine(root,"SDK",sub);
            string tool=sub=="platforms" ? "android.jar":"aapt2.exe";
            message+="\nSDK/"+sub+"  "+(Directory.Exists(path) && Array.Exists(Directory.GetDirectories(path),d=>File.Exists(Path.Combine(d,tool))) ? "OK":"Check external tools");
        }
        message+="\nIcon  "+(File.Exists(Icon)?"OK":"Missing");
        message+="\nScenes  "+(File.Exists(Menu) && File.Exists(Room)?"OK":"Missing");
        message+="\nTarget  "+EditorUserBuildSettings.activeBuildTarget;
        Debug.Log(message);
        if (!Application.isBatchMode) EditorUtility.DisplayDialog("Krusty Rush",message,"OK");
    }

    [InitializeOnLoadMethod]
    static void AfterImport()
    {
        if(!Application.isBatchMode && SessionState.GetBool(Pending,false))
            EditorApplication.delayCall+=ContinueAndroid;
    }

    static void ContinueAndroid()
    {
        if(!SessionState.GetBool(Pending,false)) return;
        if(EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall+=ContinueAndroid;
            return;
        }
        SessionState.EraseBool(Pending);
        if(EditorUserBuildSettings.activeBuildTarget==BuildTarget.Android) Android();
        else Debug.LogWarning("Switch did not finish. Choose Build Android APK after import.");
    }

    [MenuItem("Krusty Rush/Build Android APK")]
    public static void Android()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android))
        {
            CheckAndroid();
            return;
        }
        if (EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
        {
            if (!EditorUtility.DisplayDialog("Switch to Android","Switch platform and build the APK after import?","Switch and build","Cancel")) return;
            SessionState.SetBool(Pending,true);
            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android,BuildTarget.Android))
                SessionState.EraseBool(Pending);
            else EditorApplication.delayCall+=ContinueAndroid;
            return;
        }
        Configure();
        EditorUserBuildSettings.androidBuildSystem=AndroidBuildSystem.Gradle;
        Build("Android",BuildTarget.Android,false,false);
        EditorUtility.RevealInFinder("Builds/Android/KrustyRush.apk");
    }

    public static void M7() => Build("M7",BuildTarget.StandaloneWindows64,true,true);
    public static void M8() => Build("M8",BuildTarget.StandaloneWindows64,false,true);
    [MenuItem("Krusty Rush/Build Windows")]
    public static void Windows() => Build("Windows",BuildTarget.StandaloneWindows64,false,false);
    public static void All()
    {
        Configure();
        CheckAndroid();
        M7();
        M8();
        Windows();
    }

    static void Build(string stage,BuildTarget target,bool roomFirst,bool validation)
    {
        string path="Builds/"+stage+"/KrustyRush"+(target==BuildTarget.Android ? ".apk":".exe");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=Scenes(roomFirst), target=target, locationPathName=path,
            extraScriptingDefines=validation ? new[]{"SERVICE_TESTS"} : Array.Empty<string>()
        });
        Debug.Log(stage+" build: "+report.summary.result+" errors: "+report.summary.totalErrors);
        if(report.summary.result!=BuildResult.Succeeded) throw new Exception(stage+" failed");
    }
}
