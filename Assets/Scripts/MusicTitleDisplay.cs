using UnityEngine;

public class MusicTitleDisplay : MonoBehaviour
{
    [SerializeField] private SyncTextUI musicTitle;
    [SerializeField] private string fallbackTitle = "Music Title";
    //[SerializeField] private MusicData[] musics;

    private void Start()
    {
        if (musicTitle == null)
        {
            Debug.LogWarning("[MusicTitleDisplay] musicTitle が設定されていません。");
            return;
        }

        if (MusicDecider.HasSelectedMusic)
        {
            musicTitle.SetText(MusicDecider.SelectedMusic.musicTitle);
        }
        else
        {
            musicTitle.SetText(fallbackTitle);
        }

    }
}
