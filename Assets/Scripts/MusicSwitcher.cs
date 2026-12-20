using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class MusicSwitcher : MonoBehaviour
{
    // 難易度の定義
    public enum MusicLevel
    {
        Easy,
        Normal,
        Hard
    }

    // 曲名と歌手名を1セットにするための定義
    [System.Serializable]
    public struct MusicData
    {
        public string musicTitle;  // 曲名
        public string musicID;  // 曲ID（ハイスコア保持用）　例： "song_001"
        public string artistName; // 歌手名
        public string playTime; // プレイ時間
        public Sprite jacketImage; // ジャケット画像
        public MusicLevel musicLevel; // 難易度
        public AudioClip audioClip; // 曲の音声データ（セット用）
        public TimelineAsset timeline; // タイムラインデータ
        public TextAsset chart; // NotesRecorderで保存したJson
    }

    [Header("UIの要素")]
    [SerializeField] private SyncTextUI musicTitle;   // 曲名 のテキスト
    [SerializeField] private SyncTextUI artistName; // 歌手名 のテキスト
    [SerializeField] private SyncTextUI playTime; //プレイ時間 のテキスト
    [SerializeField] private SyncTextUI musicLevel; // 難易度 のテキスト
    [SerializeField] private SyncTextUI highScoreNum; // ハイスコア のテキスト


    [SerializeField] private Image jacketDisplay; // ジャケット表示用のイメージ

    [Header("プレビュー再生")]
    [SerializeField] private MusicPlayer musicPlayer;

    [Header("曲データの一覧")]
    [SerializeField] private MusicData[] musics;

    public static MusicData musicdata; // 外部から曲データを参照するためのプロパティ

    private int currentIndex = 0;

    private void Start()
    {
        // 最初の曲（0番目）を表示する
        UpdateDisplay();
    }


    // 「次の曲」ボタンから呼ぶ
    public void NextMusic()
    {
        // 曲データが1つも登録されていなければ何もしない
        if (musics == null || musics.Length == 0) return;

        // 番号を1つ進める。最後の曲の次は「剰余（%）」の計算によって0番目（最初）に戻る
        currentIndex = (currentIndex + 1) % musics.Length;
        UpdateDisplay();
    }

    // 「前の曲」ボタンから呼ぶ
    public void PrevMusic()
    {
        // 曲データが1つも登録されていなければ何もしない
        if (musics == null || musics.Length == 0) return;

        // 番号を1つ戻す。
        // 0番目の前になったときマイナスにならないよう、曲数を足してから剰余（%）をとって最後の曲にループさせる
        currentIndex = (currentIndex - 1 + musics.Length) % musics.Length;
        UpdateDisplay();
    }


    // テキストと画像を更新する処理
    private void UpdateDisplay()
    {
        if (musics == null || musics.Length == 0) return;

        // 現在選択中の曲データを配列から取り出す
        MusicData current = musics[currentIndex]; // ← ここで current を定義する

        // 曲名・歌手名・プレイ時間・ジャケット画像をそれぞれのUIに反映する
        musicTitle.SetText(current.musicTitle);
        artistName.SetText(current.artistName);
        playTime.SetText(current.playTime);
        jacketDisplay.sprite = current.jacketImage;

        // ハイスコアの読み込みと表示
        if (highScoreNum != null)
        {
            // HighScoreManagerからこの曲IDのベストスコアを取得し、文字列にして表示する
            int highScoreText = HighScoreManager.GetHighScore(current.musicID);
            highScoreNum.SetText(highScoreText.ToString());
        }

        // 難易度の文字列（EASYなど）と、難易度に応じた文字色をUIにセットする
        if (musicLevel != null)
        {
            musicLevel.SetText(
                GetMusicLevelLabel(current.musicLevel),
                GetMusicLevelColor(current.musicLevel)
                );
        }

        // 選択中の曲を自動再生
        if (musicPlayer != null)
        {
            musicPlayer.PlayMusic(current);
        }
    }

    // 難易度Enumを表示用文字列に変換
    private string GetMusicLevelLabel(MusicLevel musicLevel)
    {
        return musicLevel switch
        {
            MusicLevel.Easy => "EASY",
            MusicLevel.Normal => "NORMAL",
            MusicLevel.Hard => "HARD",
            _ => musicLevel.ToString() // 想定外の値が入った場合はそのまま文字列化
        };
    }

    // 難易度Enumに応じた文字色を返す
    private Color GetMusicLevelColor(MusicLevel level)
    {
        return level switch
        {
            MusicLevel.Easy => new Color(0.0f, 0.0f, 0.85f),   // 青
            MusicLevel.Normal => new Color(0.75f, 0.5f, 0.0f), // 黄色
            MusicLevel.Hard => new Color(0.85f, 0.0f, 0.0f), // 赤
            _ => new Color(0.1f, 0.0f, 0.1f), // ベースのこげ茶
        };
    }

    // 曲データが1曲以上登録されているかどうかを判定して返す（MusicDeciderなどで使用）
    public bool HasMusic()
    {
        return musics != null && musics.Length > 0;
    }

    // 他のスクリプトから「今選ばれている曲データ」を取得したい時用
    public MusicData GetCurrentMusic()
    {
        return musics[currentIndex];
    }
}
