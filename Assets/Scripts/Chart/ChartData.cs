using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class NotesRecord // ノーツ1個分を表すクラス
{
    public float time; // 叩く時刻
    public int lane; // レーン番号(上から0～2)
    public bool isDoubleNotes; // ダブルタップノーツか否か
    public int notesCount; // 何番目に生成されたノーツか

}


[System.Serializable]
public class ChartData // 曲1個分の譜面を表すクラス(JSONに保存・読み込みする)
{
    public string musicTitle; // 曲の名前

    public List<NotesRecord> notes = new List<NotesRecord>();
}