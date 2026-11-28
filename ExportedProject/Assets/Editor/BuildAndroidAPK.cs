// Автосборка APK: положите в Assets/Editor/ и запускайте
// меню "TimeStop → Build Android APK" (или из CLI, см. README).
using UnityEditor;
using UnityEngine;
using System.IO;

public static class BuildAndroidAPK
{
    [MenuItem("TimeStop/Build Android APK")]
    public static void Build()
    {
        var scenes = new[]
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/New Scene.unity",
        };
        foreach (var s in scenes)
            if (!File.Exists(s))
            {
                Debug.LogError($"Сцена не найдена: {s}");
                return;
            }

        string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds");
        Directory.CreateDirectory(outDir);
        string apk = Path.Combine(outDir, "TimeStop1.apk");

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = apk,
            target = BuildTarget.Android,
            options = BuildOptions.None,
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log($"APK собран: {apk} ({report.summary.totalSize / (1024 * 1024)} МБ)");
        else
            Debug.LogError($"Сборка не удалась: {report.summary.result}, ошибок: {report.summary.totalErrors}");
    }
}
