using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneBgmManager : MonoBehaviour
{
    public static SceneBgmManager Instance { get; private set; }

    [Serializable]
    public struct SceneBgmEntry
    {
        public string sceneName;   // 対象シーン名（Build Settings と一致させる）
        public AudioClip bgmClip;  // そのシーンで流す曲（空なら無音・停止）
        public bool loop;          // ループ再生するか
    }

    [Header("BGM再生用")]
    [SerializeField] private AudioSource bgmSource;

    [Header("シーンごとのBGM設定")]
    [SerializeField] private SceneBgmEntry[] sceneBgms;

    [Header("デフォルトBGM（リストにシーン毎の指定が無ければこのBGMが流れる）")]
    [SerializeField] private AudioClip defaultBgmClip;
    [SerializeField] private bool defaultLoop = true;

    private void Awake()
    {
        // すでに別のBGMマネージャーが存在する場合は、重複を防ぐために自分自身を破壊して終了する
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 自分自身を唯一のインスタンスとして登録し、シーンが切り替わっても破壊されないようにする
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // インスペクターでAudioSourceが未設定の場合、自動で取得または新規追加する
        if (bgmSource == null)
        {
            bgmSource = GetComponent<AudioSource>();
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
            }
        }

        // ゲーム開始時に勝手に音が鳴らないようにし、音の聞こえ方を「2Dサウンド（0f）」に設定する
        bgmSource.playOnAwake = false;
        bgmSource.spatialBlend = 0f;
    }

    // このオブジェクトが有効になったときに呼ばれる処理
    private void OnEnable()
    {
        // シーンが読み込まれた瞬間に OnSceneLoaded が呼ばれるようイベントを登録する
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // このオブジェクトが無効（または破棄）になったときに呼ばれる処理
    private void OnDisable()
    {
        // エラーを防ぐため、登録していたイベントを解除する
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        // 現在開いているシーン名を取得して、そのシーン用のBGMを適用する
        ApplyBgmForScene(SceneManager.GetActiveScene().name);
    }

    // シーンが切り替わるたびに自動で呼ばれる処理
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 新しく読み込まれたシーン名を使って、そのシーン用のBGMを適用する
        ApplyBgmForScene(scene.name);
    }

    // 指定されたシーン名に対応するBGMを探して再生するメソッド
    public void ApplyBgmForScene(string sceneName)
    {
        if (bgmSource == null) return;

        // シーン別リストから一致するものを探す
        if (sceneBgms != null)
        {
            foreach (var entry in sceneBgms)
            {
                // リスト内のシーン名と現在のシーン名が一致したら、その曲とループ設定を再生して処理を終わる
                if (entry.sceneName == sceneName)
                {
                    PlayClip(entry.bgmClip, entry.loop);
                    return;
                }
            }
        }

        // リストにないシーンはデフォルトBGM（未設定なら停止）
        PlayClip(defaultBgmClip, defaultLoop);
    }

    // 実際に音声ファイル（AudioClip）をセットして再生する処理
    private void PlayClip(AudioClip targetClip, bool loop)
    {
        // 再生すべき曲が設定されていない（nullの）場合は、今のBGMを止めて終了する
        if (targetClip == null)
        {
            StopBgm();
            return;
        }

        // すでに同じ曲が鳴っているなら途中から継続（シーン間で同じ曲を使いたい場合にも便利）
        if (bgmSource.clip == targetClip && bgmSource.isPlaying)
        {
            // ループ設定だけ最新の状態に更新してそのまま流し続ける
            bgmSource.loop = loop;
            return;
        }

        // 別の曲に切り替える場合は、一度止めてから新しい曲とループ設定を入れて再生する
        bgmSource.Stop();
        bgmSource.clip = targetClip;
        bgmSource.loop = loop;
        bgmSource.Play();
    }

    // BGMを停止するメソッド（外部のスクリプトからも呼び出せる）
    public void StopBgm()
    {
        // AudioSourceが存在し、かつ現在再生中であれば停止する
        if (bgmSource != null && bgmSource.isPlaying)
        {
            bgmSource.Stop();
        }
    }
}