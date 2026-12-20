using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HighScoreDemo : MonoBehaviour
{
    private const string HighScoreKey = "HighScoreDemo.Best";
    [SerializeField] private TextMeshProUGUI scoreText;

    private int score;
    private int highScore;

    void Start()
    {
        score = 0;
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        UpdateDisplay();
    }

    public void AddTenPoints()
    {
        score += 10;
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }
        UpdateDisplay();
    }
    void UpdateDisplay()
    {
        //scoreText.text = $"Score:{score}\nBest: {highScore}";
        scoreText.text = highScore.ToString();
    }
}
