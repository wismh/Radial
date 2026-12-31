using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace _Project.Editor.Building
{
    /// <summary>One click from the project to an apk that can be installed by hand.</summary>
    public static class AndroidBuild
    {
        [MenuItem("Tools/Radial/Build Android")]
        public static void Build() => Build("Builds/Radial.apk", Array.Empty<string>());

        [MenuItem("Tools/Radial/Build Android with FPS Counter")]
        public static void BuildWithFpsCounter() => Build("Builds/Radial-fps.apk", new[] { "RADIAL_FPS" });

        private static void Build(string path, string[] defines)
        {
            EditorUserBuildSettings.buildAppBundle = false;
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = path,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                extraScriptingDefines = defines,
            });

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException($"Android build {report.summary.result}: {report.summary.totalErrors} errors");
            }

            Debug.Log($"{path}: {report.summary.totalSize / 1048576f:0.0} MB in {report.summary.totalTime:mm\\:ss}");
        }
    }
}
