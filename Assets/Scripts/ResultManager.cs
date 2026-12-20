using TMPro;
using UnityEngine;

public class ResultManager : MonoBehaviour
{
    [SerializeField] private TMP_Text finalScoreText; // 今回のスコア
    [SerializeField] private TMP_Text highScoreText; // ハイスコア
    //[SerializeField] private GameObject newRecordBadge; // NEW RECORD!表示用(仮)

    void Start()
    {
        if (ScoreManager.Instance == null) return;

        // ScoreManagerから「今回のスコア」と「プレイした楽曲のID」を取得する
        int currentScore = ScoreManager.Instance.score;
        string musicID = ScoreManager.Instance.CurrentMusic.musicID;

        // ハイスコアを更新したかどうかのフラグ（初期値はfalse）
        bool isNewRecord = false;

        // 楽曲IDが正しく取得できている(空文字やnullではない)場合
        if (!string.IsNullOrEmpty(musicID))
        {
            // ハイスコアを保存する(更新された場合はtrueが返ってくる)
            isNewRecord = HighScoreManager.TrySaveHighScore(musicID, currentScore);
        }

        // 今回のスコアを表示するUI(Textなど)が設定されていれば、スコアを文字列に変換して表示する
        if (finalScoreText != null)
        {
            finalScoreText.text = currentScore.ToString();
        }

        // デバッグ用(楽曲IDと今回のスコアを表示)
        Debug.Log($"Result ID={musicID}, score={currentScore}");

        // ハイスコア表示用のUIが設定されており、かつ楽曲IDが有効な場合
        if (highScoreText != null && !string.IsNullOrEmpty(musicID))
        {
            // 保存されている最新のハイスコアを取得する
            int bestScore = HighScoreManager.GetHighScore(musicID);
            // ハイスコアをUIに表示する
            highScoreText.text = bestScore.ToString();
        }

        //if (newRecordBadge != null)
        //{
        //    newRecordBadge.SetActive(isNewRecord);
        //}
    }
}
