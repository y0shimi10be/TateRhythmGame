using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class TimelineDirector : MonoBehaviour
{
    [SerializeField] private PlayableDirector playableDirector;
    [SerializeField] private string resultSceneName = "ResultScene";

    // シーン遷移が二重に実行されるのを防ぐためのフラグ
    private bool isTransitioning = false;

    // このオブジェクトが有効になったときに呼ばれる処理
    private void OnEnable()
    {
        if (playableDirector != null)
        {
            // Timelineの再生が停止（終了）した瞬間に OnTimelineStopped が呼ばれるようイベントを登録する
            playableDirector.stopped += OnTimelineStopped;
        }
    }

    // このオブジェクトが無効（または破棄）になったときに呼ばれる処理
    private void OnDisable()
    {
        if (playableDirector != null)
        {
            // メモリリークやエラーを防ぐため、登録していたイベントを解除する
            playableDirector.stopped -= OnTimelineStopped;
        }
    }

    // ゲームシーン開始時に呼ばれる処理
    private void Start()
    {
        // PlayableDirectorが未設定ならエラーを出して中断する
        if (playableDirector == null)
        {
            Debug.LogError("PlayableDirector が設定されていません。");
            return;
        }

        // 選曲画面を通らずに（直接このシーンからテスト再生した場合など）曲データがない場合
        if (!MusicDecider.HasSelectedMusic)
        {
            Debug.LogWarning("選択された曲データがありません。インスペクタ上の既存Timelineがあればそのまま再生します。");

            // すでにインスペクターにTimelineがセットされていれば、それをテスト再生する
            if (playableDirector.playableAsset != null)
            {
                playableDirector.Play();
            }
            return;
        }

        // 選曲画面で決定された曲のデータを取得する
        var selectedMusic = MusicDecider.SelectedMusic;

        // 選択された曲データの中に、Timelineのアセットが入っていない場合はエラーを出して中断する
        if (selectedMusic.timeline == null)
        {
            Debug.LogError($"曲「{selectedMusic.musicTitle}」に TimelineAsset が設定されていません。");
            return;
        }

        // 選択された曲のTimelineをセットして再生
        playableDirector.playableAsset = selectedMusic.timeline;
        playableDirector.Play();
    }

    // Timelineの再生が終了（または停止）したときに呼ばれる
    private void OnTimelineStopped(PlayableDirector director)
    {
        // 別のDirectorからの通知である場合、またはすでにシーン遷移中の場合は何もしない
        if (director != playableDirector || isTransitioning) return;

        // シーン遷移中フラグを立てる
        isTransitioning = true;
        // リザルトシーンを読み込む
        SceneManager.LoadScene(resultSceneName);
    }
}