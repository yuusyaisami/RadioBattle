using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraEffects : MonoBehaviour
{
    private Camera mainCamera; // メインカメラ
    private Vector3 shakeOffset = Vector3.zero;
    private Vector2 originalPosition;
    private float shakeTimeRemaining = 0f;
    private float shakePowerX = 0f, shakePowerY = 0f;
    private float shakeFrequency = 30f;
    private float fadeAlpha = 0f;
    private float zoom = 1f; // ズームレベル（1.0は通常、2.0は2倍ズームなど）
    private float initOrthographicSize;
    // 追加フィールド
    private bool isVerticalOscillation = false; // 上下揺れON/OFF
    private float verticalOscillationAmplitude = 0.2f; // 振幅
    private float verticalOscillationFrequency = 0.5f; // 1秒間に何回往復するか（Hz）
    private float verticalOscillationTime = 0f; // 経過時間
    private bool isCantFade = false;
    public Image fadeImage;
    private Coroutine fadeCoroutine;
    private Coroutine zoomCoroutine;
    private void Awake()
    {
        // フェード用イメージの自動セット（Canvas/Screen Overlayの子に設置推奨）
        Transform fadeCanvas = transform.Find("FadeCanvas");
        if (fadeCanvas != null)
            fadeImage = fadeCanvas.GetComponentInChildren<Image>();

        mainCamera = Camera.main; // メインカメラの取得
        if (mainCamera == null)
        {
            mainCamera = GetComponent<Camera>();
        }
        initOrthographicSize = mainCamera.orthographicSize;
        originalPosition = mainCamera.transform.position;
    }
    private void Start()
    {
        // 初期化処理
        GlobalEventManager.Instance.OnCameraStartVerticalOscillation += StartVerticalOscillation;
        GlobalEventManager.Instance.OnCameraEndVerticalOscillation += StopVerticalOscillation;
        GlobalEventManager.Instance.OnCameraFadeOut += FadeOut;
        GlobalEventManager.Instance.OnCameraFadeIn += FadeIn;
    }
    public void SetPosition(Vector3 position)
    {
        if (mainCamera != null)
        {
            originalPosition = position;
        }
    }
    public Vector2 GetPosition()
    {
        return originalPosition;
    }

    // カメラ揺れ
    public void Shake(float duration, float powerX, float powerY, float frequency = 30f)
    {
        shakeTimeRemaining = duration;
        shakePowerX = powerX;
        shakePowerY = powerY;
        shakeFrequency = frequency;
    }
    /// <summary>
    /// カメラ上下オシレーション開始
    /// </summary>
    public void StartVerticalOscillation(float amplitude, float frequency)
    {
        verticalOscillationAmplitude = amplitude;
        verticalOscillationFrequency = frequency;
        isVerticalOscillation = true;
        verticalOscillationTime = 0f;
    }

    /// <summary>
    /// カメラ上下オシレーション停止
    /// </summary>
    public void StopVerticalOscillation()
    {
        isVerticalOscillation = false;
        verticalOscillationTime = 0f;
    }

    // カメラズーム
    public void SetZoom(float zoomLevel, float duration = 0.5f)
    {
        zoom = zoomLevel;
        if (zoomCoroutine != null) StopCoroutine(zoomCoroutine);
        zoomCoroutine = StartCoroutine(ZoomCoroutine(zoom, duration));
    }
    public IEnumerator ZoomCoroutine(float targetZoom, float duration)
    {
        float firstOrthographicSize = mainCamera.orthographicSize;
        float targetOrthographicSize = initOrthographicSize / targetZoom;
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);
            mainCamera.orthographicSize = Mathf.Lerp(firstOrthographicSize, targetOrthographicSize, t);
            yield return null;
        }
        mainCamera.orthographicSize = targetOrthographicSize;
        zoom = targetZoom; // ズームレベルを更新
        zoomCoroutine = null; // コルーチン完了後はnullに戻す
    }

    // 毎フレーム: 揺れの合成
    public Vector3 GetOffset()
    {
        if (shakeTimeRemaining > 0)
        {
            shakeTimeRemaining -= Time.deltaTime;
            float percent = Mathf.Clamp01(shakeTimeRemaining);
            float x = Mathf.PerlinNoise(Time.time * shakeFrequency, 0) * 2 - 1;
            float y = Mathf.PerlinNoise(0, Time.time * shakeFrequency) * 2 - 1;
            shakeOffset = new Vector3(x * shakePowerX * percent, y * shakePowerY * percent, 0f);

        }
        else
        {
            shakeOffset = Vector3.zero;
        }
        return shakeOffset;
    }
    private void Update()
    {
        // 上下オシレーション
        float yOscillate = 0f;
        if (isVerticalOscillation)
        {
            verticalOscillationTime += Time.deltaTime;
            // サイン波: sin(2πft) 振幅A
            yOscillate = verticalOscillationAmplitude * Mathf.Sin(2 * Mathf.PI * verticalOscillationFrequency * verticalOscillationTime);
        }

        // カメラの揺れ
        Vector3 offset = GetOffset();
        if (mainCamera != null)
        {
            mainCamera.transform.position = new Vector3(
                originalPosition.x,
                originalPosition.y + yOscillate,
                mainCamera.transform.position.z
            ) + offset;
        }
    }

    // フェード演出（in: 透明→黒, out: 黒→透明）
    public void FadeIn(float duration)
    {
        StartFade(1f, 0f, duration);
    }
    public void FadeOut(float duration)
    {
        StartFade(0f, 1f, duration);
    }
    public void SetCantFade(bool isCantFade)
    {
        this.isCantFade = isCantFade;
    }
    public void StartFadeCustom(float to, float duration)
    {
        StartFade(fadeAlpha, to, duration);
    }

    private void StartFade(float from, float to, float duration)
    {
        if (isCantFade) return;
        if (fadeImage == null) return;
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        // 即時に設定する場合
        if (duration <= 0f)
        {
            fadeAlpha = to;
            var col = fadeImage.color;
            fadeImage.color = new Color(col.r, col.g, col.b, fadeAlpha);
        }
        // フェードコルーチンを開始
        else
            fadeCoroutine = StartCoroutine(FadeRoutine(from, to, duration));
    }
    private IEnumerator FadeRoutine(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            fadeAlpha = Mathf.Lerp(from, to, t / duration);
            var col = fadeImage.color;
            fadeImage.color = new Color(col.r, col.g, col.b, fadeAlpha);
            yield return null;
        }
        fadeAlpha = to;
        var finalCol = fadeImage.color;
        fadeImage.color = new Color(finalCol.r, finalCol.g, finalCol.b, fadeAlpha);
    }
}
