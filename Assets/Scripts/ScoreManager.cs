using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "IngameScene";
    [SerializeField] private TextMeshProUGUI scoreNum;
    [SerializeField] private string scoreNumObjectName = "ScoreNum"; // ヒエラルキー上のオブジェクト名
    public static ScoreManager Instance { get; private set; }
    public MusicSwitcher.MusicData CurrentMusic { get; private set; } // 現在の曲データを保持するプロパティ
    public int score { get; private set; }

    void Awake()
    {
        // すでに別のScoreManagerが存在する場合は、
        // 重複を防ぐために自分自身を破壊して終了する（シングルトンパターン）
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        // 自分自身を唯一のインスタンスとして登録し、
        // シーンが切り替わっても破壊されないようにする
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // シーンが読み込まれた瞬間に OnSceneLoaded メソッドが呼ばれるようイベントを登録する
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // このオブジェクトが破壊されるときに呼ばれる処理
    private void OnDestroy()
    {
        // エラーを防ぐため、登録していたシーン読み込みイベントを解除する
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // 選曲画面などから「これからプレイする曲のデータ」を受け取って保存するメソッド
    public void SetCurrentMusic(MusicSwitcher.MusicData music)
    {
        CurrentMusic = music;
    }

    void Start()
    {
        // スコア表示用のUI（Textなど）が設定されていれば、現在のスコアを画面に表示する
        if (scoreNum != null)
        {
            scoreNum.text = score.ToString();
        }
    }

    // シーンが切り替わるたびに自動で呼ばれる処理
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == gameSceneName)
        {
            // シーン内にあるスコア表示用のUIを探して変数にセットする
            FindScoreNum();
            // 前回のプレイのスコアが残らないよう、スコアを0にリセットする
            ResetScore();
        }
        else
        {
            // インゲーム以外のシーンではスコア表示UIを持たない
            scoreNum = null;
            //UpdateScoreUI();
        }
    }

    // 画面上のスコア表示UIを最新の数値に書き換える処理
    private void UpdateScoreUI()
    {
        // UIが正しく取得できていれば、スコアを文字列に変換してテキストに反映する
        if (scoreNum != null)
        {
            scoreNum.text = score.ToString();
        }
    }


    // シーン内からテキストを探して割り当てる
    private void FindScoreNum()
    {
        GameObject obj = GameObject.Find(scoreNumObjectName);
        if (obj != null)
        {
            scoreNum = obj.GetComponent<TextMeshProUGUI>();
        }
    }



    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();
    }
    public void ResetScore()
    {
        score = 0;
        UpdateScoreUI();
    }
}