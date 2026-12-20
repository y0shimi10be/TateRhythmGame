using TMPro;
using UnityEngine;

public class SyncTextUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI mainText;
    [SerializeField] private TextMeshProUGUI OutlineText;

    // テキストの内容だけ変更する時
    public void SetText(string text)
    {
        mainText.text = text;
        OutlineText.text = text;
    }

    // テキストの内容と同時に、文字色も変更する時(例：難易度) 
    // オーバーロード
    public void SetText(string text,Color color) 
    {
        SetText(text);
        mainText.color = color;
    }
}
