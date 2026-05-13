using System.Collections;
using UnityEngine;

// 様々なEasing関数をまとめたクラス
public static class Easing
{
    /// <summary>直線的な補間（リニア補間）。速度一定。</summary>
    public static float Linear(float t) => t;

    /// <summary>加速せずに減速だけする補間。最後で減速する。</summary>
    public static float EaseOutQuad(float t) => t * (2 - t);

    /// <summary>最初だけ加速する補間。始めが遅く、後で速く。</summary>
    public static float EaseInQuad(float t) => t * t;

    /// <summary>加速と減速の両方を持つ補間。中央で最高速になる。</summary>
    public static float EaseInOutQuad(float t) =>
        t < 0.5f ? 2f * t * t : -1f + (4f - 2f * t) * t;

    /// <summary>減速しながら、オーバーシュートして戻る動き。</summary>
    public static float EaseOutBack(float t, float s = 1.70158f)
    {
        t = t - 1f;
        return (t * t * ((s + 1f) * t + s) + 1f);
    }

    /// <summary>加速しながら、最初に少し引き戻される動き。</summary>
    public static float EaseInBack(float t, float s = 1.70158f)
    {
        return t * t * ((s + 1f) * t - s);
    }

    /// <summary>始めに引き戻され、最後はオーバーシュートする動き。</summary>
    public static float EaseInOutBack(float t, float s = 1.70158f)
    {
        s *= 1.525f;
        t *= 2f;
        if (t < 1f)
            return 0.5f * (t * t * ((s + 1f) * t - s));
        t -= 2f;
        return 0.5f * (t * t * ((s + 1f) * t + s) + 2f);
    }

    /// <summary>バウンド（跳ねる）するような動き。EaseOut（最後に減速してバウンド）。</summary>
    public static float EaseOutBounce(float t)
    {
        if (t < 1 / 2.75f)
            return 7.5625f * t * t;
        else if (t < 2 / 2.75f)
        {
            t -= 1.5f / 2.75f;
            return 7.5625f * t * t + 0.75f;
        }
        else if (t < 2.5 / 2.75f)
        {
            t -= 2.25f / 2.75f;
            return 7.5625f * t * t + 0.9375f;
        }
        else
        {
            t -= 2.625f / 2.75f;
            return 7.5625f * t * t + 0.984375f;
        }
    }

    /// <summary>EaseOutQuadを逆にする（時間から逆算する）。</summary>
    public static float InverseEaseOutQuad(float y)
    {
        return 1 - Mathf.Sqrt(1 - y);
    }
    /// <summary>弾むように伸び縮みしながら減速する動き（Elastic）。</summary>
    public static float EaseOutElastic(float t)
    {
        if (t == 0f || t == 1f) return t;
        return Mathf.Pow(2, -10 * t) * Mathf.Sin((t - 0.075f) * (2 * Mathf.PI) / 0.3f) + 1f;
    }
    /// <summary>円形に沿うような滑らかな減速。</summary>
    public static float EaseOutCirc(float t)
    {
        return Mathf.Sqrt(1f - (t - 1f) * (t - 1f));
    }
    /// <summary>最初は遅く、最後に急激に加速する（指数関数的）。</summary>
    public static float EaseInExpo(float t)
    {
        return (t == 0f) ? 0f : Mathf.Pow(2f, 10f * (t - 1f));
    }


    public static IEnumerator DelayAction(float delay, System.Action action)
    {
        yield return new WaitForSeconds(delay);
        action?.Invoke();
    }
    public static IEnumerator DelayFrameAction(int frames, System.Action action)
    {
        for (int i = 0; i < frames; i++)
        {
            yield return null; // フレーム待ち
        }
        action?.Invoke();
    }

}
