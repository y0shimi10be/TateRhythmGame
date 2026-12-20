using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Notes : MonoBehaviour
{
    [SerializeField] protected float speed = 10f;
    [SerializeField] protected int points = 100;
    protected int directions = 1; // ノーツの進行方向(正数は右方向、負数は左方向)
    protected Animator animator;
    protected bool isStopped = false; // 停止状態を管理するフラグ
    protected bool isJudged = false; // 判定済みかどうかをを管理するフラグ
    protected bool isInGood = false;
    protected bool isInBad = false;



    protected virtual void Start()
    {
        animator = GetComponent<Animator>();
    }

    protected virtual void Update()
    {
        if (isStopped) return;

        MoveAndDestroy();

        // iPhone 対応：Space・左クリック・タップをまとめて TapInput で調べる
        if (TapInput.WasTapped())
        {
            JudgeInput();
        }
        else if (isInBad)
        {
            MissProcess();
        }
    }

    protected void MoveAndDestroy() // 移動と画面外削除の処理
    {
        transform.Translate(speed * directions * Time.deltaTime, 0, 0);

        if (transform.position.x > 11)
        {
            Destroy(gameObject);
        }
    }

    protected void JudgeInput()
    {
        if (isInGood)
        {
            if (isJudged) return;

            FindFirstObjectByType<ScoreManager>().AddScore(points);

            animator.SetTrigger("NotesTap");

            isStopped = true;
            isJudged = true;

            Debug.Log("hit!");

            Destroy(gameObject, 1f); // 1秒後にオブジェクトを削除
        }
    }

    protected void MissProcess()
    {
        if (isJudged) return;

        animator.SetTrigger("NotesMiss");
        isJudged = true;

        Debug.Log("Bad....");
    }

    protected void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("JudgArea")) isInGood = true;
    }

    protected void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("JudgArea")) isInBad = true;
    }
}