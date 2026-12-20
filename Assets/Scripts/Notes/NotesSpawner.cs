using UnityEngine;

public class NotesSpawner : MonoBehaviour
{
    // 通常ノーツ
    [SerializeField] private GameObject NotesPrefab;
    [SerializeField] private Vector2 spawnPosition = new Vector2(-7f, 0);

    // 同時押しノーツ
    [SerializeField] private GameObject NotesDoublePrefab;
    [SerializeField] private Vector2 spawnDoublePosition = new Vector2(-7f, 0);


    public void Spawn()
    {
        if (NotesPrefab == null) return;

        // NotesPrefabのコピーを、指定した座標（spawnPosition）に、
        // 回転なし（Quaternion.identity）の状態で生成する
        Instantiate(NotesPrefab, spawnPosition, Quaternion.identity);
    }
    public void SpawnDouble()
    {
        if (NotesDoublePrefab == null) return;

        Instantiate(NotesDoublePrefab, spawnDoublePosition, Quaternion.identity);
    }

}
