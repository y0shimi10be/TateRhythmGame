#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Build;
using UnityEngine;

// iPhone 用ビルドの設定（iOS ビルドを行う Mac で使う）
public static class IOSBuildSetup
{
    [MenuItem("Tools/iOS 用の設定をする")]
    static void Setup()
    {
        // 画面は横向きだけ（左右どちらに持っても回転する）
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        // iOS の Bundle Identifier（世界で1つの名前にする）
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.softrime.tobe.rhythmgame");

        AssetDatabase.SaveAssets();
        Debug.Log("iOS 用の設定をしました（横向き固定、Bundle Identifier = com.softrime.tobe.rhythmgame）");
    }

    // iOS 向けにビルドして、プロジェクトの隣の RhythmGame_iOSBuild フォルダに Xcode プロジェクトを書き出す
    [MenuItem("Tools/iOS ビルド")]
    static void Build()
    {
        string outputPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "RhythmGame_iOSBuild"));
        var options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = outputPath,
            target = BuildTarget.iOS,
            targetGroup = BuildTargetGroup.iOS,
            // 2回目からは「追加」で書き出す（Xcode で設定した Team などを消さないため）
            options = Directory.Exists(outputPath) ? BuildOptions.AcceptExternalModificationsToPlayer : BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"iOS ビルド：{report.summary.result}（{outputPath}）");
    }
}
#endif
