using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    // 指定した曲データを再生する
    public void PlayMusic(MusicSwitcher.MusicData music, bool restartIfSameClip = true)
    {
        // AudioSourceが未設定（null）ならエラーを防ぐため処理を中断する
        if (audioSource == null) return;

        // 渡された曲データに音声ファイル（AudioClip）が入っていない場合
        if (music.audioClip == null)
        {
            // 今流れている音を止めて、セットされている音声ファイルを空にして終了する
            audioSource.Stop();
            audioSource.clip = null;
            return;
        }

        // 同じクリップで、頭から再生し直さない指定なら何もしない
        if (!restartIfSameClip && audioSource.clip == music.audioClip && audioSource.isPlaying)
        {
            return;
        }

        // 現在再生中の音を一度停止する
        audioSource.Stop();
        // 新しい音声ファイルをAudioSourceにセットする
        audioSource.clip = music.audioClip;
        // 再生を開始する
        audioSource.Play();
    }

    // プレビュー再生を止める（シーン遷移時などに呼ぶ）
    public void StopPreview()
    {
        // AudioSourceが設定されており、かつ現在再生中であれば停止する
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}