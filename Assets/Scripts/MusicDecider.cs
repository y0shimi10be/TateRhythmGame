using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

public class MusicDecider : MonoBehaviour
{
    // 選択された曲データを保持（別シーンからも参照可能）
    public static MusicSwitcher.MusicData SelectedMusic { get; private set; }
    public static bool HasSelectedMusic { get; private set; }

    [SerializeField] private MusicSwitcher musicSwitcher;
    [SerializeField] private MusicPlayer previewPlayer; // 遷移前にプレビューを止める場合
    [SerializeField] private string nextSceneName = "InGameScene";


    // 選択中の曲データを確定して保存する（SceneDirectorからも呼べる）
    public static void SetSelectedMusic(MusicSwitcher.MusicData music)
    {
        SelectedMusic = music;
        HasSelectedMusic = true;
    }

    // プレイボタンのOnClick()にアタッチ
    public void DecideAndMoveScene()
    {
        // 選曲管理(musicSwitcher)が存在しない、
        // または曲データが1つも登録されていない場合は
        // 警告を出して処理を中断する
        if (musicSwitcher == null || !musicSwitcher.HasMusic())
        {
            Debug.LogWarning("曲データが設定されていません。");
            return;
        }

        // プレビュー（試聴）再生用のプレイヤーがあれば、試聴音楽を停止する
        if (previewPlayer != null)
        {
            previewPlayer.StopPreview();
        }

        // 現在選択されている曲のデータを取得し、ローカル変数と静的変数（またはプロパティ）に保存する
        MusicSwitcher.MusicData current = musicSwitcher.GetCurrentMusic();
        SelectedMusic = musicSwitcher.GetCurrentMusic();
        HasSelectedMusic = true;

        // ScoreManagerが存在すれば、
        // これからプレイする曲のデータをセットする（リザルト画面などで使うため）
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.SetCurrentMusic(current);
        }
        else
        {
            Debug.LogWarning("[MusicDecider] ScoreManager.Instance が null です。");
        }
        // 画面フェード用のマネージャー（SceneFader）があれば、
        // フェード演出付きで非同期にシーンを切り替える

        if (SceneFader.Instance != null)
        {
            SceneFader.Instance.FadeToSceneAsync(nextSceneName);
        }
        else
        {
            // SceneFaderがない場合は、演出なしで即座に次のシーンを読み込む
            SceneManager.LoadScene(nextSceneName);
        }
    }
}