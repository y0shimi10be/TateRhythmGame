using UnityEngine;
using UnityEngine.UI;

public class MenuIngame : MonoBehaviour
{
    [SerializeField] private Button PauseButton;
    [SerializeField] private Button BackButton;
    [SerializeField] private GameObject PauseImage;



    void Start()
    {
        PauseImage.SetActive(false);
        PauseButton.onClick.AddListener(Pause);
        BackButton.onClick.AddListener(Resume);
    }

    void Pause()
    {
        Time.timeScale = 0;
        PauseImage.SetActive(true);
    }
    void Resume()
    {
        Time.timeScale = 1;
        PauseImage.SetActive(false);
    }
}
