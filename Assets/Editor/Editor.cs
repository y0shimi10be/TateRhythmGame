using UnityEditor;
using UnityEngine;

public class Editor : EditorWindow
{
    [MenuItem("Tools/Sample Tool")]
    public static void ShowWindow()
    {
        GetWindow<Editor>("Sample Tool");
    }

    private void OnGUI()
    {
        if (GUILayout.Button("ログ出力"))
        {
            Debug.Log("エディタ拡張から実行された");
        }
    }
}
