using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using UnityEngine.UIElements;

// ノーツを叩く入力をまとめて調べるクラス（iPhone 対応のために追加）
//   PC     ：Space キー・左クリック（ダブルは Space ＋ F）
//   iPhone ：画面タップ（ダブルは 2 本指で同時にタップ）
// iPhone にはキーボードとマウスがないので、Keyboard.current / Mouse.current は null になる。
// null のまま .spaceKey などを読むとエラーになるため、ここで必ず null を確かめてから読む。
public static class TapInput
{
    const string LineMainObjectName = "LineMain";
    const string LeftButtonObjectName = "LeftButton";

    // 通常ノーツ：LineMain が（指の数に関わらず）このフレームでタップされたか
    public static bool WasTapped()
    {
        if (IsPausedOrJustResumed()) return false;

        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame) return true;

        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && !IsOverButton(mouse.position.ReadValue())) return true;

        var touchscreen = Touchscreen.current;
        if (touchscreen == null) return false;

        foreach (TouchControl touch in touchscreen.touches)
        {
            if (touch.press.wasPressedThisFrame)
            {
                Vector2 pos = touch.position.ReadValue();
                if (!IsOverButton(pos) && IsTouchingTarget(pos, LineMainObjectName))
                {
                    return true;
                }
            }
        }

        return false;
    }

    // ダブルノーツ：
    // (LineMain 押下中 && LeftButton タップ瞬間) または (LeftButton 押下中 && LineMain タップ瞬間)
    public static bool WasDoubleTapped()
    {
        if (IsPausedOrJustResumed()) return false;

        // PC：今までと同じ条件（Space か左クリック ＋ F）
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (keyboard != null)
        {
            bool clicked = mouse != null && mouse.leftButton.wasPressedThisFrame;
            if (((keyboard.spaceKey.isPressed || clicked) && keyboard.fKey.wasPressedThisFrame) ||
                ((keyboard.spaceKey.wasPressedThisFrame || clicked) && keyboard.fKey.isPressed))
            {
                return true;
            }
        }

        // iPhone：LineMain と LeftButton の組み合わせ判定
        var touchscreen = Touchscreen.current;
        if (touchscreen == null) return false;

        bool lineMainPressed = false;
        bool lineMainJustTapped = false;
        bool leftButtonPressed = false;
        bool leftButtonJustTapped = false;

        foreach (TouchControl touch in touchscreen.touches)
        {
            if (!touch.press.isPressed && !touch.press.wasReleasedThisFrame) continue;

            Vector2 pos = touch.position.ReadValue();
            if (IsOverButton(pos)) continue;

            bool isPressedNow = touch.press.isPressed;
            bool isJustPressed = touch.press.wasPressedThisFrame;

            if (IsTouchingTarget(pos, LineMainObjectName))
            {
                if (isPressedNow) lineMainPressed = true;
                if (isJustPressed) lineMainJustTapped = true;
            }

            if (IsTouchingTarget(pos, LeftButtonObjectName))
            {
                if (isPressedNow) leftButtonPressed = true;
                if (isJustPressed) leftButtonJustTapped = true;
            }
        }

        bool lineMainHeldAndLeftTapped = lineMainPressed && leftButtonJustTapped;
        bool leftHeldAndLineMainTapped = leftButtonPressed && lineMainJustTapped;

        return lineMainHeldAndLeftTapped || leftHeldAndLineMainTapped;
    }

    // 一時停止中か、一時停止から戻った直後か
    static float lastPausedTime = -1f;

    static bool IsPausedOrJustResumed()
    {
        if (Time.timeScale == 0f)
        {
            lastPausedTime = Time.unscaledTime;
            return true;
        }
        return lastPausedTime >= 0f && Time.unscaledTime - lastPausedTime < 0.1f;
    }

    // 指定した画面座標が targetName（またはその子オブジェクト）に触れているか
    static bool IsTouchingTarget(Vector2 screenPosition, string targetName)
    {
        var eventSystem = EventSystem.current;
        if (eventSystem == null) return false;

        var data = new PointerEventData(eventSystem) { position = screenPosition };
        hits.Clear();
        eventSystem.RaycastAll(data, hits);

        foreach (var hit in hits)
        {
            Transform current = hit.gameObject.transform;
            while (current != null)
            {
                if (current.name == targetName) return true;
                current = current.parent;
            }
        }

        return false;
    }

    // 一時停止ボタンなどを押したときに、ノーツの判定まで反応しないようにする
    static readonly List<RaycastResult> hits = new List<RaycastResult>();

    static bool IsOverButton(Vector2 screenPosition)
    {
        var eventSystem = EventSystem.current;
        if (eventSystem == null) return false;

        var data = new PointerEventData(eventSystem) { position = screenPosition };
        hits.Clear();
        eventSystem.RaycastAll(data, hits);

        foreach (var hit in hits)
        {
            // LineMain、LeftButton（またはその子要素）の場合は「他のボタン」とみなさない
            if (IsNamedObject(hit.gameObject.transform, LineMainObjectName)
                || IsNamedObject(hit.gameObject.transform, LeftButtonObjectName))
            {
                continue;
            }

            if (hit.gameObject.GetComponentInParent<Selectable>() != null)
            {
                return true;
            }
        }

        return false;
    }

    static bool IsNamedObject(Transform start, string targetName)
    {
        Transform current = start;
        while (current != null)
        {
            if (current.name == targetName) return true;
            current = current.parent;
        }
        return false;
    }
}