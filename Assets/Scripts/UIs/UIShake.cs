using UnityEngine;

public class UIShake : MonoBehaviour
{
    public RectTransform targetRect;
    private Vector2 originalAnchoredPosition;

    private float shakeTimeRemaining = 0f;
    private float shakePowerX = 0f, shakePowerY = 0f;
    private float shakeFrequency = 30f;
    private Vector2 shakeOffset = Vector2.zero;

    private void Awake()
    {
        if (targetRect == null)
            targetRect = GetComponent<RectTransform>();

        originalAnchoredPosition = targetRect.anchoredPosition;
    }

    public void Shake(float duration, float powerX, float powerY, float frequency = 30f)
    {
        shakeTimeRemaining = duration;
        shakePowerX = powerX;
        shakePowerY = powerY;
        shakeFrequency = frequency;
    }

    private void Update()
    {
        // 揺れの計算
        if (shakeTimeRemaining > 0)
        {
            shakeTimeRemaining -= Time.deltaTime;
            float percent = Mathf.Clamp01(shakeTimeRemaining);

            // 乱数でもいいが、PerlinNoiseなら自然な揺れになる
            float x = Mathf.PerlinNoise(Time.time * shakeFrequency, 0) * 2f - 1f;
            float y = Mathf.PerlinNoise(0, Time.time * shakeFrequency) * 2f - 1f;
            shakeOffset = new Vector2(x * shakePowerX * percent, y * shakePowerY * percent);
        }
        else
        {
            shakeOffset = Vector2.zero;
        }

        // パネルの位置に揺れOffsetを適用
        if (targetRect != null)
            targetRect.anchoredPosition = originalAnchoredPosition + shakeOffset;
    }

    public void SetOriginalPosition(Vector2 pos)
    {
        originalAnchoredPosition = pos;
        if (targetRect != null)
            targetRect.anchoredPosition = pos;
    }

    public Vector2 GetOriginalPosition()
    {
        return originalAnchoredPosition;
    }

    public bool IsShaking => shakeTimeRemaining > 0f;
}
