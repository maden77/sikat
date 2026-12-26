using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Sikat.EditorTools
{
    /// <summary>
    /// Entry point untuk GitHub Actions (game-ci/unity-builder):
    /// buildMethod = Sikat.EditorTools.CiBuilder.PerformBuild
    ///
    /// Scene tidak perlu di-commit: method ini memanggil SceneBuilder
    /// untuk merakit scene di dalam editor CI, lalu memanggil BuildPipeline
    /// untuk menghasilkan APK Android.
    /// </summary>
    public static class CiBuilder
    {
        public static void PerformBuild()
        {
            Debug.Log("[Sikat] Mulai build Android (CI)...");

            // Rakit scene dari aset (sama seperti menu Sikat > Build Main Scene).
            SceneBuilder.BuildMainScene();

            string[] scenePaths = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            const string buildDir = "Builds/Android";
            string buildFile = buildDir + "/sikat.apk";

            var options = new BuildPlayerOptions
            {
                scenes = scenePaths,
                locationPathName = buildFile,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[Sikat] APK berhasil dibuat: {buildFile} ({summary.totalSize} bytes)");
                EditorApplication.Exit(0);
            }

            Debug.LogError($"[Sikat] Build gagal, result = {summary.result}, errorCount = {summary.totalErrors}");
            EditorApplication.Exit(1);
        }
    }
}
