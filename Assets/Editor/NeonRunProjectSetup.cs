using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class NeonRunProjectSetup
{
    private const string ApplicationId = "com.lilttd4lbaby23.neonrun";
    private const string PrototypeScenePath = "Assets/Scenes/NeonRunPrototype.unity";

    [MenuItem("Neon Run/Setup Android TV Project")]
    public static void SetupAndroidTVProject()
    {
        ConfigurePlayerSettings();
        PrototypeSceneCreator.CreatePrototypeScene();
        EnsureRuntimeMaterial();
        AssetDatabase.Refresh();

        if (!File.Exists(PrototypeScenePath))
        {
            throw new BuildFailedException(
                "Prototype scene was not created. Save or discard the current scene and run setup again.");
        }

        Debug.Log(
            "Neon Run Android TV project setup is complete. " +
            "The prototype scene is in Build Settings. Use the Android TV " +
            "build commands to create a sideload APK or Play Store App Bundle.");
    }

    [MenuItem("Neon Run/Configure Android TV Player Settings")]
    public static void ConfigurePlayerSettings()
    {
        PlayerSettings.companyName = "Neon Run Studio";
        PlayerSettings.productName = "Neon Run";
        PlayerSettings.bundleVersion = "0.1.0";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.runInBackground = false;
        PlayerSettings.SetApplicationIdentifier(
            BuildTargetGroup.Android,
            ApplicationId);
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(
            BuildTargetGroup.Android,
            ScriptingImplementation.IL2CPP);

        Debug.Log(
            $"Configured Android ID {ApplicationId}, landscape orientation, " +
            "Android API 26 minimum, ARM64, and IL2CPP.");
    }

    private static void EnsureRuntimeMaterial()
    {
        const string materialPath = "Assets/Resources/Materials/NeonRunStandard.mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(materialPath) != null)
        {
            return;
        }

        Shader standardShader = Shader.Find("Standard");
        if (standardShader == null)
        {
            throw new BuildFailedException(
                "Unity's Standard shader is unavailable; cannot create runtime materials.");
        }

        if (!AssetDatabase.IsValidFolder("Assets/Resources/Materials"))
        {
            AssetDatabase.CreateFolder("Assets/Resources", "Materials");
        }

        Material material = new Material(standardShader);
        AssetDatabase.CreateAsset(material, materialPath);
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Neon Run/Build Android TV APK")]
    public static void BuildAndroidTVApk()
    {
        BuildAndroidTV(false);
    }

    [MenuItem("Neon Run/Build Android TV App Bundle")]
    public static void BuildAndroidTVAppBundle()
    {
        BuildAndroidTV(true);
    }

    private static void BuildAndroidTV(bool buildAppBundle)
    {
        if (!File.Exists(PrototypeScenePath))
        {
            throw new BuildFailedException(
                "Prototype scene is missing. Run Neon Run > Setup Android TV Project first.");
        }

        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android,
                BuildTarget.Android))
        {
            throw new BuildFailedException(
                "Could not switch to Android. Install Android Build Support in Unity Hub.");
        }

        string extension = buildAppBundle ? "aab" : "apk";
        string buildPath = $"Build/AndroidTV/NeonRun.{extension}";
        Directory.CreateDirectory(Path.GetDirectoryName(buildPath));
        bool previousBundleSetting = EditorUserBuildSettings.buildAppBundle;
        BuildReport report;
        try
        {
            EditorUserBuildSettings.buildAppBundle = buildAppBundle;
            report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { PrototypeScenePath },
                locationPathName = buildPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
        }
        finally
        {
            EditorUserBuildSettings.buildAppBundle = previousBundleSetting;
        }

        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new BuildFailedException(
                $"Android build failed: {report.summary.result}. " +
                "See the Unity Console for details.");
        }

        Debug.Log(
            $"Android TV {(buildAppBundle ? "App Bundle" : "APK")} built at " +
            $"{Path.GetFullPath(buildPath)} " +
            $"({report.summary.totalSize / (1024 * 1024)} MB).");
    }
}
