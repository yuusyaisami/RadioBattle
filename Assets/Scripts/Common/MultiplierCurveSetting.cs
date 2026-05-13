using UnityEngine;
using Sirenix.OdinInspector;

public enum MultiplierCurveMode { Amplify, Attenuate, SignedSymmetric }
public enum AfterCapAttenuateMode { HoldAtMin, DecayToZero } // ★追加
[System.Serializable, InlineProperty, HideReferenceObjectPicker]
public class MultiplierCurveSetting
{
    [LabelText("モード"), EnumToggleButtons]
    public MultiplierCurveMode mode = MultiplierCurveMode.Amplify;

    [LabelText("基準値 (倍率=1)"), MinValue(0)]
    public float baseValue = 10f;

    [LabelText("最小倍率"), MinValue(0)]
    public float minMultiplier = 0.2f;

    [LabelText("最大倍率"), MinValue(0)]
    public float maxMultiplier = 1.5f;

    [LabelText("カーブ強度"), Range(0,1)]
    public float scaling = 0f;

    [LabelText("キャップ開始 x"), MinValue(0)]
    public float capValue = 20f;

    [LabelText("キャップ以降の傾き")]
    public float afterCapFactor = 0.04f;

    [LabelText("キャップ以降の挙動")]
    public AfterCapAttenuateMode attenuateAfterCap = AfterCapAttenuateMode.HoldAtMin;

    // ★ テスト入力と即時計算の表示
    [FoldoutGroup("テスト"), LabelText("testX"), PropertyRange(-100, 5000)]
    public float testX = 0f;

    [FoldoutGroup("テスト"), ShowInInspector, ReadOnly, LabelText("Evaluate(testX)")]
    public float Preview => Evaluate(testX);

    public float Evaluate(float x)
    {
        float v = mode switch
        {
            MultiplierCurveMode.SignedSymmetric => EvaluateSignedSymmetric(x),
            MultiplierCurveMode.Amplify         => EvaluateAmplify(x),
            MultiplierCurveMode.Attenuate       => EvaluateAttenuate(x),
            _ => 1f
        };


        // clampを切った場合でも負値は嫌なら 0 で下限
        v = Mathf.Max(0f, v);
        return v;
    }

    private float EvaluateAmplify(float x)
    {
        if (x <= baseValue)
            return Mathf.Lerp(minMultiplier, 1f, Shape(x / Mathf.Max(0.0001f, baseValue)));
        if (x <= capValue)
            return Mathf.Lerp(1f, maxMultiplier, Shape((x - baseValue) / Mathf.Max(0.0001f, capValue - baseValue)));
        return maxMultiplier;
    }

    private float EvaluateAttenuate(float x)
    {
        if (x <= baseValue)
            return Mathf.Lerp(maxMultiplier, (maxMultiplier + minMultiplier) / 2, Shape(x / Mathf.Max(0.0001f, baseValue)));

        if (x >= capValue)
            return Mathf.Lerp((maxMultiplier + minMultiplier) / 2, minMultiplier, Shape((x - baseValue) / Mathf.Max(0.0001f, capValue - baseValue)));

        // ★ capを超えた先の挙動を選択
        switch (attenuateAfterCap)
        {
            case AfterCapAttenuateMode.HoldAtMin:
                return minMultiplier; // 頭打ち

            case AfterCapAttenuateMode.DecayToZero:
                // min から 0 に単調減少（負にはならない）。afterCapFactor が大きいほど早く 0 に近づく
                // 例：有理関数型の減衰
                float over = x - capValue;
                float k = Mathf.Max(1e-4f, Mathf.Abs(afterCapFactor));
                return minMultiplier;

            default:
                return minMultiplier;
        }
    }
    // ★ 0（正確には baseValue）を中心に対称：
    //   x=base → 1
    //   x=base - cap → min
    //   x=base + cap → max
    private float EvaluateSignedSymmetric(float x)
    {
        float dx   = x - baseValue;               // 中心からの差
        float sign = Mathf.Sign(dx);              // 負側/正側
        if (sign == 0f) sign = 1f;                // 0は正側として扱う
        float dist = Mathf.Abs(dx);               // 中心からの距離

        // 0〜cap を 0〜1 に正規化（S字補正あり）
        float t = dist / Mathf.Max(1e-4f, capValue);
        t = Mathf.Clamp01(t);
        t = Shape(t);

        // 中心〜cap の内側：1 から min/max へ補間
        float v = (sign > 0f)
            ? Mathf.Lerp(1f, maxMultiplier, t)    // 正側
            : Mathf.Lerp(1f, minMultiplier, t);   // 負側

        // cap を超えた先：傾き afterCapFactor で直線延長（0なら頭打ち）
        if (dist > capValue && Mathf.Abs(afterCapFactor) > 0f)
        {
            float extra = (dist - capValue) * Mathf.Abs(afterCapFactor);
            v += (sign > 0f) ? +extra : -extra;
        }

        return Mathf.Clamp(v, minMultiplier, maxMultiplier);
    }
    private float Shape(float t)
    {
        if (scaling <= 0f) return t;
        float s = Mathf.SmoothStep(0f, 1f, Mathf.SmoothStep(0f, 1f, t));
        return Mathf.Lerp(t, s, scaling);
    }
}
