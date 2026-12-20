using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

// JSONの譜面を読み込み、Timelineの再生時刻に合わせてノーツを出す
// 曲の再生・演出・曲が終わったらResultへ進む処理は、Timeline(TimelineDirector)が行う
public class ChartPlayer : MonoBehaviour
{
    [SerializeField] private TextAsset chartJson; // NotesRecorderで保存したJson
    [SerializeField] private PlayableDirector director; // TimelineDirectorのPlayableDirector
    [SerializeField] private NotesSpawner[] laneSpawners; // NotesSpawnLane0～2をこの順に
    [SerializeField] private float audioStartTime = 3f; // Timeline上で曲が鳴り始める時刻(秒)
    [SerializeField] private float travelTime = 1.3f; // 出現から判定エリアまでの時間(秒)

    private List<NotesRecord> notes = new List<NotesRecord>();
    private int nextIndex = 0; // 次に出すノーツの番号


    void Start()
    {
        // chartJsonに譜面がアタッチされていれば再生する
        // TimeLineDirectorのif (!MusicDecider.HasSelectedMusic)～と同じ考え方
        if (MusicDecider.HasSelectedMusic)
        {
            chartJson = MusicDecider.SelectedMusic.chart;
        }
        // 譜面が設定されていなければ何もしない(Signalで作った曲はそのまま遊べる)
        if (chartJson == null) return;

        ChartData chart = JsonUtility.FromJson<ChartData>(chartJson.text);
        notes = chart.notes;
        notes.Sort((a, b) => a.time.CompareTo(b.time)); // 念のため時刻の順にならべる
    }

    void Update()
    {
        //  director.state == PlayState.Playing 再生中か否か
        if (director == null || director.state != PlayState.Playing) return;

        // Timelineの今の時刻(秒)
        double timelineTime = director.time;
        // 「曲の開始時間　+　叩く時間 - 移動時間」になったノーツを出す(1フレームに複数あることもあるのでifよりwhile)
        while (nextIndex < notes.Count && audioStartTime + notes[nextIndex].time - travelTime <= timelineTime)
        {
            Spawn(notes[nextIndex]);
            nextIndex++;
        }
    }

    void Spawn(NotesRecord note)
    {
        // (対象となる元の値,最小値,最大値)
        int lane = Mathf.Clamp(note.lane, 0, laneSpawners.Length - 1);
        // もしノーツがダブルタップノーツなら、指定したレーンにダブルタップノーツを生成する
        if (note.isDoubleNotes) laneSpawners[lane].SpawnDouble();
        // それ以外は、指定したレーンに通常ノーツを生成する
        else laneSpawners[lane].Spawn();
    }
}
