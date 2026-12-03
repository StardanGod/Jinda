#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Menu: Arrow Plus > Build Android APK. Creates the (empty) start scene, sets Android settings, builds Builds/ArrowPlus.apk.</summary>
public static class BuildAndroid
{
    [MenuItem("Arrow Plus/Build Android APK")]
    public static void Build()
    {
        const string scenePath = "Assets/Scenes/Boot.unity";
        if (!System.IO.File.Exists(scenePath))
        {
            System.IO.Directory.CreateDirectory("Assets/Scenes");
            var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(sc, scenePath);   // GameApp builds everything at runtime
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        PlayerSettings.productName = "Arrow Plus";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.arrowplus.game");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        System.IO.Directory.CreateDirectory("Builds");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { scenePath }, locationPathName = "Builds/ArrowPlus.apk", target = BuildTarget.Android, options = BuildOptions.None });
        Debug.Log("Arrow Plus build: " + report.summary.result);
    }
}
#endif
