using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace EnglishAdventure.Editor
{
    public static class InternalAndroidBuild
    {
        public static void Build()
        {
            string[] arguments = Environment.GetCommandLineArgs();
            int outputIndex = Array.IndexOf(arguments, "-buildOutput") + 1;
            if (outputIndex == 0 || outputIndex >= arguments.Length ||
                !arguments[outputIndex].EndsWith(".apk", StringComparison.OrdinalIgnoreCase))
                throw new BuildFailedException("Pass an APK path with -buildOutput.");

            string outputPath = Path.GetFullPath(arguments[outputIndex]);
            string[] scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled)
                .Select(scene => scene.path).ToArray();
            if (scenes.FirstOrDefault() != "Assets/_Project/Scenes/Bootstrap.unity")
                throw new BuildFailedException("Bootstrap must be the first enabled scene.");

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            bool previousBundle = EditorUserBuildSettings.buildAppBundle;
            bool previousExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
            try
            {
                EditorUserBuildSettings.buildAppBundle = false;
                EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
                BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    target = BuildTarget.Android,
                    scenes = scenes,
                    locationPathName = outputPath,
                    options = BuildOptions.Development,
                });
                if (report.summary.result != BuildResult.Succeeded || !File.Exists(outputPath))
                    throw new BuildFailedException($"Android APK build failed with result {report.summary.result}.");
            }
            finally
            {
                EditorUserBuildSettings.buildAppBundle = previousBundle;
                EditorUserBuildSettings.exportAsGoogleAndroidProject = previousExport;
            }
        }
    }
}
