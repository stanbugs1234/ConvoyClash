using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ConvoyClash.Editor
{
    public class ConvoyClashBuildPipeline : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform == BuildTarget.iOS)
                InjectIosFirebaseConfig();
        }

        static void InjectIosFirebaseConfig()
        {
            const string src = "Assets/GoogleService-Info.plist";
            const string dst = "Assets/Plugins/iOS/GoogleService-Info.plist";

            if (!File.Exists(src))
            {
                Debug.LogWarning("[Build] GoogleService-Info.plist not found at Assets/. iOS Firebase will not work.");
                return;
            }

            Directory.CreateDirectory("Assets/Plugins/iOS");
            File.Copy(src, dst, overwrite: true);
            Debug.Log("[Build] GoogleService-Info.plist copied to iOS Plugins.");
        }

        [MenuItem("ConvoyClash/Build iOS")]
        public static void BuildIOS()
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/_Project/Scenes/Boot.unity" },
                locationPathName = "Builds/iOS",
                target = BuildTarget.iOS,
                options = BuildOptions.None,
            };

            SetIOSPlayerSettings();
            BuildPipeline.BuildPlayer(options);
        }

        [MenuItem("ConvoyClash/Build Android")]
        public static void BuildAndroid()
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/_Project/Scenes/Boot.unity" },
                locationPathName = "Builds/Android/ConvoyClash.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };

            SetAndroidPlayerSettings();
            BuildPipeline.BuildPlayer(options);
        }

        static void SetIOSPlayerSettings()
        {
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.convoyclash.game");
            PlayerSettings.iOS.targetOSVersionString = "16.0";
            PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1);
        }

        static void SetAndroidPlayerSettings()
        {
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.convoyclash.game");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)35;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        }
    }
}
