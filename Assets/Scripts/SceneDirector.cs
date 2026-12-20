using UnityEngine;

public class SceneDirector : MonoBehaviour
{
    [SerializeField] private MusicSwitcher musicSwitcher;
    [SerializeField] private MusicPlayer previewPlayer;

    public void OnClick(string nextSceneName)
    {
        // 現在選ばれている曲データを保存
        if (musicSwitcher != null && musicSwitcher.HasMusic())
        {
            MusicDecider.SetSelectedMusic(musicSwitcher.GetCurrentMusic());
        }
        else
        {
            Debug.LogWarning("SceneDirector: musicSwitcher が未設定か、曲データが空です。");
        }

        // 曲選択画面のプレビュー音声（AudioSource）を停止
        if (previewPlayer != null)
        {
            previewPlayer.StopPreview();
        }

        // フェード付きで次シーンへ遷移
        if (SceneFader.Instance != null)
        {
            SceneFader.Instance.FadeToSceneAsync(nextSceneName);
        }
        else
        {
            Debug.LogWarning("SceneDirector: SceneFader.Instance が見つかりません。");
        }
    }
}