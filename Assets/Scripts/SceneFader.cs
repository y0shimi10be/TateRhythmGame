using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance { get; private set; }

    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 1.0f;
    [SerializeField] private bool fadeInOnSceneStart = true;

    bool isFading;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (fadeInOnSceneStart && fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 1f;
            fadeCanvasGroup.blocksRaycasts = true;
            fadeCanvasGroup.DOFade(0f, fadeDuration)
                .OnComplete(() => fadeCanvasGroup.blocksRaycasts = false);
        }
    }

    public void FadeToSceneAsync(string sceneName)
    {
        if (isFading) return;
        isFading = true;

        if (fadeCanvasGroup == null)
        {
            var op = SceneManager.LoadSceneAsync(sceneName);
            op.completed += _ => isFading = false;
            return;
        }

        fadeCanvasGroup.DOFade(1f, fadeDuration)
            .OnStart(() => fadeCanvasGroup.blocksRaycasts = true)
            .OnComplete(() =>
            {
                var op = SceneManager.LoadSceneAsync(sceneName);
                op.completed += _ => FadeIn();
            });
    }

    /// 外部からフェードインだけ使いたいとき用
    public void FadeIn()
    {
        fadeCanvasGroup.alpha = 1f;
        fadeCanvasGroup.DOFade(0f, fadeDuration)
            .OnComplete(() =>
            {
                fadeCanvasGroup.blocksRaycasts = false;
                isFading = false;
            });
    }
}