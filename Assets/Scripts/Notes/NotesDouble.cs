using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class NotesDouble : Notes
{

    protected override void Start()
    {
        base.Start();
        points = 200;
    }
    protected override void Update()
    {
        if (isStopped) return;

        MoveAndDestroy();

        // iPhone 対応：Space＋F・左クリック＋F・2本指タップをまとめて TapInput で調べる
        if (TapInput.WasDoubleTapped())
        {
            JudgeInput();
        }
        else if (isInBad)
        {
            MissProcess();
        }
    }
}