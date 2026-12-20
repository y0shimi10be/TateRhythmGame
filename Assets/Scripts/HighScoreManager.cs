using UnityEngine;

public class HighScoreManager : MonoBehaviour
{
    // 曲IDから保存キーを作る（例："HighScore_song_001"）
    private static string GetKey(string musicID)
    {
        return "HighScore_" + musicID;
    }

    // 保存済みのハイスコアを取得する（なければ0）
    public static int GetHighScore(string musicID)
    {
        // Unity標準の簡易データ保存機能（PlayerPrefs）から整数値を取り出す
        return PlayerPrefs.GetInt(GetKey(musicID), 0);
    }

    // 今回のスコアが高ければ保存してtrueを返す、そうでなければfalseを返す
    public static bool TrySaveHighScore(string musicID, int currentScore)
    {
        // 現在保存されているハイスコアを取得する
        int savedHighScore = GetHighScore(musicID);

        // デバッグ用として、曲ID・今回のスコア・保存済みのスコアをコンソールに表示する
        Debug.Log($"[HighScore確認] ID: '{musicID}' / 今回: {currentScore} / 保存済: {savedHighScore}");

        // 今回のスコアが、保存済みのハイスコアを上回ったら、
        if (currentScore > savedHighScore)
        {
            // 新しいハイスコアをセットして保存する
            PlayerPrefs.SetInt(GetKey(musicID), currentScore);
            PlayerPrefs.Save(); 
            return true; // ハイスコアを更新した(=true)を呼び出し元に返す
        }

        return false;
    }
}
