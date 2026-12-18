using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SeguryOpenWorld.EditorTools
{
    public static class AndroidBuild
    {
        public static void Build()
        {
            try
            {
                Debug.Log("SEGURY: GENERATING MAIN SCENE");

                MainSceneGenerator.GenerateScene();

                string outputDirectory = "build/Android";
                Directory.CreateDirectory(outputDirectory);

                string outputPath =
                    outputDirectory + "/SEGURY-OPEN-WORLD.apk";

                PlayerSettings.productName = "SEGURY OPEN WORLD";

                PlayerSettings.SetApplicationIdentifier(
                    NamedBuildTarget.Android,
                    "com.segury.systems.openworld"
                );

                string[] scenes =
                {
                    "Assets/_Project/Scenes/MainScene.unity"
                };

                BuildPlayerOptions options = new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = outputPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                Debug.Log("SEGURY: STARTING ANDROID BUILD");

                BuildReport report =
                    BuildPipeline.BuildPlayer(options);

                if (report.summary.result != BuildResult.Succeeded)
                {
                    Debug.LogError(
                        "SEGURY BUILD FAILED: " +
                        report.summary.result
                    );

                    EditorApplication.Exit(1);
                    return;
                }

                Debug.Log("SEGURY APK CREATED: " + outputPath);
                EditorApplication.Exit(0);
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }
    }
}
