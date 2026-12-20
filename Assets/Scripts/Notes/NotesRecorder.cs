using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;

// 曲を流しながらキーをたたいて、譜面を記録する
// Space = 通常ノーツ、F = ダブルノーツ、ESC = 途中で保存

public class NotesRecorder : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private float inputDelay = 0f; // 叩くのが遅れる分、記録時間から引く(秒)
    //[SerializeField] private int laneCount = 3;

    private ChartData chart = new ChartData();
    //private int nextLane = 0;

    private bool wasPlaying = false;
    // 一度でも音が鳴ったか否か(曲が終わったor曲が始まる前 = false なので、「一度でも鳴った」ことを記録するためにbool型)
    private bool saved = false;
    // 保存済みか否か(保存が2回以上走らないためにbool型)

    void Start()
    {
        chart.musicTitle = audioSource.clip.name;
        audioSource.Play();
        Debug.Log("記録開始：ESC = 途中で保存\n■通常：J = 0レーン、K = 1レーン、L = 2レーン　■ダブル：U = 0レーン、I = 1レーン、O = 2レーン");
    }

    void Update()
    {
        if (saved) return;

        // レーン指定なし(上から順)の場合
        //if (Keyboard.current.spaceKey.wasPressedThisFrame) Record(false);
        //if (Keyboard.current.fKey.wasPressedThisFrame) Record(true);

        // レーン位置を指定して生成
        if (Keyboard.current.jKey.wasPressedThisFrame) Record(0, false); // 0番目/通常
        if (Keyboard.current.kKey.wasPressedThisFrame) Record(1, false); // 1番目/通常
        if (Keyboard.current.lKey.wasPressedThisFrame) Record(2, false); // 2番目/通常

        if (Keyboard.current.uKey.wasPressedThisFrame) Record(0, true); // 0番目/ダブル
        if (Keyboard.current.iKey.wasPressedThisFrame) Record(1, true); // 1番目/ダブル
        if (Keyboard.current.oKey.wasPressedThisFrame) Record(2, true); // 2番目/ダブル

        if (audioSource.isPlaying) wasPlaying = true;

        // 曲が終わったらorESCキーで保存
        if ((wasPlaying && !audioSource.isPlaying) || Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Save();
        }
    }

    void Record(int targetLane, bool isDoubleNotes)
    {
        var note = new NotesRecord  // new NotesRecordでノーツを作る
        {
            notesCount = chart.notes.Count + 1,
            time = audioSource.time - inputDelay,
            lane = targetLane,
            isDoubleNotes = isDoubleNotes
        };

        chart.notes.Add(note);

        // レーン指定なし(上から順)の場合
        //nextLane = (nextLane + 1) % laneCount; // 0120120..の順で回す
        Debug.Log($"{note.time:F2}秒、レーン{note.lane}、{(isDoubleNotes ? "ダブル" : "通常")}、{chart.notes.Count}個目");
    }

    void Save()
    {
        saved = true;
        audioSource.Stop();

        // Application.dataPathは、エディタではこのプロジェクトのAssetsフォルダの場所
        string folder = Path.Combine(Application.dataPath, "Charts");

        // Directory.CreateDirectory(パス) = フォルダ作成（要using System.IO;）
        Directory.CreateDirectory(folder);

        // Path.Combine(Application.dataPath, "Charts") で Assets/ Charts になる
        string path = Path.Combine(folder, chart.musicTitle + ".json");


        // File.WriteAllText = 文字列の書き出し(パス, 文字列)
        // JsonUtility.ToJson(chart, true) で、ChartDataがJSONの文字列になる。
        // true を付けると、改行入りで読みやすくなる。
        File.WriteAllText(path, JsonUtility.ToJson(chart, true));

        Debug.Log($"{chart.notes.Count}個のノーツを保存しました：{path}");

        // 以下、エディタで動かした時だけ使われる
        // ビルドしたゲームにはUnityEditorがないので、こう囲んでおかないとビルドエラーになる
#if UNITY_EDITOR
        // Projectウィンドウにすぐ表示されるよう、Unityにフォルダの変化を知らせる
        UnityEditor.AssetDatabase.Refresh();
#endif
    }
}