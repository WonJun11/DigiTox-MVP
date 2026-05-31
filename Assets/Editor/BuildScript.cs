// Assets/Editor/BuildScript.cs
// Unity CLI 배치 빌드용 스크립트 - 에디터에서만 실행됩니다.
using UnityEditor;
using UnityEngine;
using System;
using System.Linq;

public class BuildScript
{
    public static void BuildAndroid()
    {
        // 커맨드라인 인자에서 출력 경로 파싱
        string[] args = Environment.GetCommandLineArgs();
        string outputPath = "Builds/Android/DigiTox.apk";

        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "-customBuildPath" && i + 1 < args.Length)
            {
                outputPath = args[i + 1];
                break;
            }
        }

        Debug.Log($"[BuildScript] 빌드 시작 → {outputPath}");

        // Player Settings
        PlayerSettings.companyName = "DigiTox";
        PlayerSettings.productName = "DigiTox";
        PlayerSettings.applicationIdentifier = "com.digitox.mvp";
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        // 씬 목록
        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            // 씬이 빌드 세팅에 없으면 SampleScene 기본 사용
            scenes = new[] { "Assets/Scenes/SampleScene.unity" };
            Debug.LogWarning("[BuildScript] 빌드 씬 미설정 → SampleScene 사용");
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildPipeline.BuildPlayer(options);
        Debug.Log("[BuildScript] 빌드 완료");
    }
}
