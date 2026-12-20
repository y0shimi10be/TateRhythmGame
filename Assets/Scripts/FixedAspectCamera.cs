using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 横に長いスマホでも、PC と同じ 16:9 の見た目で遊べるようにする（iPhone 対応のために追加）
// 画面が 16:9 より横に長いときは左右に、縦に長いときは上下に黒い帯を入れる。
// このゲームはレーンの線など一部の絵が UI の Canvas の大きさに合わせて動くため、
// 画面の比率が変わると線の位置がずれたり見えなくなったりする。16:9 に固定すればそれが起きない。
public class FixedAspectCamera : MonoBehaviour
{
    const float TargetAspect = 16f / 9f;

    Camera backgroundCamera;
    int lastWidth, lastHeight;
    bool needApply = true;

    // ゲームが始まったときに一度だけ呼ばれ、ずっと残るオブジェクトを作る
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        // "FixedAspectCamera" という名前の空のゲームオブジェクトを新しく作成する
        var go = new GameObject("FixedAspectCamera");
        // オブジェクトはDontDestroy
        DontDestroyOnLoad(go);
        // 作成したオブジェクトに、アスペクト比を制御するスクリプト(コンポーネント)を追加する
        go.AddComponent<FixedAspectCamera>();
    }

    void Awake()
    {
        // 黒い帯を塗るためのカメラ（何も映さず、画面全体を黒で塗るだけ）
        backgroundCamera = gameObject.AddComponent<Camera>();
        backgroundCamera.depth = -100;      // ほかのカメラより先に描く
        backgroundCamera.cullingMask = 0; // カメラが映すレイヤーを「Nothing（0）」にし、3DモデルやUIなどを一切映さないようにする
        backgroundCamera.clearFlags = CameraClearFlags.SolidColor;  // 画面を単色で塗りつぶす
        backgroundCamera.backgroundColor = Color.black; // 塗りつぶす色の指定(黒)

        // 新しいシーンが読み込まれた(切り替わった)瞬間に実行される処理を登録する
        SceneManager.sceneLoaded += (scene, mode) =>
        {
            Apply();           // すぐに合わせる
            needApply = true;  // 念のため、次のフレームでももう一度合わせる
        };
    }

    // 画面の大きさが変わったとき（回転など）とシーンが切り替わったときに合わせ直す
    void LateUpdate()
    {
        if (needApply || Screen.width != lastWidth || Screen.height != lastHeight)
        {
            Apply();
        }
    }

    void Apply()
    {
        // 再計算が必要かどうかのフラグを下ろし、現在の画面の幅と高さを記録しておく
        // （次回のサイズ変更検知用）
        needApply = false;
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        float screenAspect = (float)Screen.width / Screen.height; // 現在の端末・ウィンドウの縦横比（幅 ÷ 高さ）を計算する

        // カメラの描画範囲（Viewport Rect）の初期値を「画面全体（0〜1）」に設定する
        Rect rect = new Rect(0f, 0f, 1f, 1f);

        if (screenAspect > TargetAspect)        // 横に長い → 左右に帯
        {
            float width = TargetAspect / screenAspect; // 目標の比率に収めるための「幅の割合（0.0〜1.0）」を計算
            rect = new Rect((1f - width) / 2f, 0f, width, 1f); // 左右の余白が均等になるよう、X座標をずらして描画範囲を設定
        }
        else if (screenAspect < TargetAspect)   // 縦に長い → 上下に帯
        {
            float height = screenAspect / TargetAspect; // 目標の比率に収めるための「高さの割合（0.0〜1.0）」を計算
            rect = new Rect(0f, (1f - height) / 2f, 1f, height); // 上下の余白が均等になるよう、Y座標をずらして描画範囲を設定
        }

        // シーン内に存在するすべてのカメラを取得して順番にチェックする
        foreach (var cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            // 背景用の黒塗りカメラ（backgroundCamera）以外のカメラに、計算した描画範囲（rect）を適用する
            if (cam != backgroundCamera) cam.rect = rect;
        }

        // UI の大きさも 16:9 の範囲に合わせる。
        // 横に長い画面では「高さ」に、縦に長い画面では「幅」に合わせて拡大すると、
        // 黒い帯の内側（16:9 の範囲）にちょうど収まる。
        float match = screenAspect >= TargetAspect ? 1f : 0f;

        // シーン内に存在するすべてのCanvasScaler（UIのサイズ自動調整コンポーネント）を取得して順番に処理する
        foreach (var scaler in FindObjectsByType<CanvasScaler>(FindObjectsSortMode.None))
        {
            // UIのスケールモードが「画面サイズに合わせる（ScaleWithScreenSize）」以外に設定されている場合はスキップする
            if (scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize) continue;

            // 拡大・縮小の基準モードを「幅と高さの比率で決める（MatchWidthOrHeight）」に設定する
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

            // 最初に決めた基準値（1f = 高さに合わせる、0f = 幅に合わせる）を適用する
            scaler.matchWidthOrHeight = match;
        }
    }
}
