using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BarrierPortBuilder
{
    [MenuItem("BarrierXPort/Configure Project")]
    public static void ConfigureProject()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/Bridge.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Title.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/S01.unity", true)
        };

        PlayerSettings.companyName = "Pinkapp";
        PlayerSettings.productName = "BARRIER X";
        PlayerSettings.bundleVersion = "1.3.0";
        PlayerSettings.Android.bundleVersionCode = 13;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.pinkapp.barrier.x64");
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.pinkapp.barrier.x64");

        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)35;

        PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetArchitecture(NamedBuildTarget.iOS, 1);

        // Keep legacy UnityEngine.Input working in Unity 6.
        var psAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
        if (psAsset != null && psAsset.Length > 0)
        {
            var so = new SerializedObject(psAsset[0]);
            var prop = so.FindProperty("activeInputHandler");
            if (prop != null)
            {
                prop.intValue = 0; // Input Manager (Old)
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[BarrierXPort] Project configured.");
    }

    [MenuItem("BarrierXPort/Build Android 64-bit APK")]
    public static void BuildAndroidApk()
    {
        ConfigureProject();

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        string localSdk = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "Android", "Sdk");
        string defaultSdk = UnityEditor.Android.AndroidExternalToolsSettings.sdkRootPath;
        if (!File.Exists(Path.Combine(defaultSdk ?? "", "cmdline-tools", "latest", "bin", "sdkmanager.bat"))
            && File.Exists(Path.Combine(localSdk, "cmdline-tools", "latest", "bin", "sdkmanager.bat")))
        {
            UnityEditor.Android.AndroidExternalToolsSettings.sdkRootPath = localSdk;
        }
        string r27cNdk = Path.Combine(localSdk, "ndk", "27.2.12479018");
        if (Directory.Exists(r27cNdk))
            UnityEditor.Android.AndroidExternalToolsSettings.ndkRootPath = r27cNdk;

        Directory.CreateDirectory("Builds");
        var options = new BuildPlayerOptions
        {
            scenes = new[]
            {
                "Assets/Scenes/Bridge.unity",
                "Assets/Scenes/Title.unity",
                "Assets/Scenes/S01.unity"
            },
            locationPathName = "Builds/BarrierX64.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"[BarrierXPort] Build failed: {report.summary.result} ({report.summary.totalErrors} errors)");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log($"[BarrierXPort] Built: {options.locationPathName} ({report.summary.totalSize / (1024f * 1024f):F1} MB)");
    }
}
