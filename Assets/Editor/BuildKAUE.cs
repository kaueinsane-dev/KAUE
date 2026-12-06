using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Build em batchmode (sem abrir a janela do Unity).
/// Uso:
///   Unity -batchmode -nographics -projectPath <projeto> \
///     -executeMethod BuildKAUE.BuildAndroid -logFile build.log -quit
/// Gera KAUE.apk em build/Android/ (a pasta que o workflow do GitHub
/// Actions publica como artefato KAUE-APK).
/// </summary>
public static class BuildKAUE
{
    /// <summary>
    /// Build completo para CI (GitHub Actions / game-ci):
    /// cria as cenas com o SetupCompleto e depois gera o APK.
    /// Uso no game-ci: buildMethod: BuildKAUE.BuildAndroidCompleto
    /// </summary>
    public static void BuildAndroidCompleto()
    {
        SetupCompleto.CreateScenes();
        BuildAndroid();
    }

    public static void BuildAndroid()
    {
        string[] scenes = new string[]
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/Game.unity"
        };

        foreach (string s in scenes)
        {
            if (!System.IO.File.Exists(System.IO.Path.Combine(Application.dataPath, s.Substring("Assets/".Length))))
            {
                Debug.LogError("[BuildKAUE] Cena nao encontrada: " + s + " - rode SetupCompleto.CreateScenes primeiro.");
                EditorApplication.Exit(2);
                return;
            }
        }

        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        PlayerSettings.companyName = "Kaue Games";
        PlayerSettings.productName = "KAUE";
        PlayerSettings.applicationIdentifier = "com.kauegames.kaue";
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        // O workflow do GitHub Actions publica o artefato a partir de
        // build/Android, então o APK precisa sair nessa pasta.
        string projectRoot = System.IO.Directory.GetParent(Application.dataPath).FullName;
        string outputDir = System.IO.Path.Combine(projectRoot, "build", "Android");
        System.IO.Directory.CreateDirectory(outputDir);
        string outputPath = System.IO.Path.Combine(outputDir, "KAUE.apk");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        Debug.Log("[BuildKAUE] Iniciando build Android -> " + outputPath);
        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        Debug.Log("[BuildKAUE] Resultado: " + summary.result + " | erros: " + summary.totalErrors + " | tamanho: " + summary.totalSize + " bytes");

        if (summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(3);
            return;
        }
        Debug.Log("[BuildKAUE] APK GERADO: " + outputPath);
    }
}
