using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// 失敗した場合でも、成功した場合でも、PlayerやRadioのステータスに影響を与える 失敗のほうがメリットは小さいが場合によっては有利に働くこともある
[System.Serializable]
public class StatusEffectData
{
    public List<PlayerBaseEffect> playerEffects; // Player関連のstatusに影響を与える数値
    public List<RadioBaseEffect> radioEffects; // Radio関連のstatusに影響を与える度合い
                                               // プレイヤーのステータスによって最終的な数値に対して倍率がかかる
    public RadioMultiplierWeightEffects radioMultiplierWeightEffects; // ラジオのステータスに対する倍率

    public PlayerBaseEffect GetPlayerEffect(PlayerStatusType status)
    {
        return playerEffects.Find(e => e.status == status);
    }
    public void Initialize()
    {
        playerEffects = new List<PlayerBaseEffect>();
        foreach (PlayerStatusType status in System.Enum.GetValues(typeof(PlayerStatusType)))
        {
            playerEffects.Add(new PlayerBaseEffect { status = status });
        }
        radioEffects = new List<RadioBaseEffect>();
        foreach (RadioStatusType status in System.Enum.GetValues(typeof(RadioStatusType)))
        {
            radioEffects.Add(new RadioBaseEffect { status = status });
        }
        radioMultiplierWeightEffects = new RadioMultiplierWeightEffects();
        radioMultiplierWeightEffects.viewerEffect = new List<PlayerMultiplierWeightEffect>();
        radioMultiplierWeightEffects.reputationEffect = new List<PlayerMultiplierWeightEffect>();
        radioMultiplierWeightEffects.attentionEffect = new List<PlayerMultiplierWeightEffect>();
        radioMultiplierWeightEffects.noveltyEffect = new List<PlayerMultiplierWeightEffect>();
    }
}
// card二つにbaseAmountが計算された後、multiplierが適用される
[System.Serializable]
public class PlayerBaseEffect
{
    public PlayerStatusType status; // 対象のプレイヤーのステータス
    public float baseAmount = 0f; // 効果の基本値
}
[System.Serializable]
public class RadioBaseEffect
{
    public RadioStatusType status; // 対象のラジオのステータス
    public float baseAmount = 0f; // 効果の基本値
}
// statusの値によって、効果の倍率が変わる
[System.Serializable]
public class PlayerMultiplierWeightEffect
{
    public PlayerStatusType status; // 対象のプレイヤーのステータス
    public float weight = 1f; // 効果の重み
}
[System.Serializable]
public class RadioMultiplierWeightEffect
{
    public RadioStatusType status; // 対象のラジオのステータス
    public float weight = 1f; // 効果の重み
}
[System.Serializable]
public class RadioMultiplierWeightEffects
{
    public List<PlayerMultiplierWeightEffect> viewerEffect;
    public List<PlayerMultiplierWeightEffect> reputationEffect;
    public List<PlayerMultiplierWeightEffect> attentionEffect;
    public List<PlayerMultiplierWeightEffect> noveltyEffect;

    public RadioMultiplierWeightEffects()  // ★ 確実に非null化
    {
        viewerEffect     = new List<PlayerMultiplierWeightEffect>();
        reputationEffect = new List<PlayerMultiplierWeightEffect>();
        attentionEffect  = new List<PlayerMultiplierWeightEffect>();
        noveltyEffect    = new List<PlayerMultiplierWeightEffect>();
    }

    // ★ static にして副作用をなくす
    public static RadioMultiplierWeightEffects Multiply(RadioMultiplierWeightEffects a, RadioMultiplierWeightEffects b)
    {
        // null 安全化（null は「全て1.0」のつもりなので空リスト扱い）
        a ??= new RadioMultiplierWeightEffects();
        b ??= new RadioMultiplierWeightEffects();

        var w = new RadioMultiplierWeightEffects();
        w.viewerEffect     = MultiplyListUnion(a.viewerEffect,     b.viewerEffect);
        w.reputationEffect = MultiplyListUnion(a.reputationEffect, b.reputationEffect);
        w.attentionEffect  = MultiplyListUnion(a.attentionEffect,  b.attentionEffect);
        w.noveltyEffect    = MultiplyListUnion(a.noveltyEffect,    b.noveltyEffect);
        return w;
    }

    // ★ 和集合×デフォルト1.0
    private static List<PlayerMultiplierWeightEffect> MultiplyListUnion(
        List<PlayerMultiplierWeightEffect> a, List<PlayerMultiplierWeightEffect> b)
    {
        var dict = new Dictionary<PlayerStatusType, float>();

        if (a != null)
        {
            foreach (var e in a)
                if (e != null) dict[e.status] = e.weight;     // Aの値で初期化
        }

        if (b != null)
        {
            foreach (var e in b)
            {
                if (e == null) continue;
                if (dict.TryGetValue(e.status, out float w))
                    dict[e.status] = w * e.weight;            // 共通キーは掛け算
                else
                    dict[e.status] = 1f * e.weight;           // 片側のみ→1×b
            }
        }

        // 片側のみ(A)にあったキーはそのまま（= 1×a）
        var result = new List<PlayerMultiplierWeightEffect>(dict.Count);
        foreach (var kv in dict)
            result.Add(new PlayerMultiplierWeightEffect { status = kv.Key, weight = kv.Value });

        return result;
    }

    public float GetWeight(RadioStatusType statusType, PlayerStatusType playerStatusType)
    {
        List<PlayerMultiplierWeightEffect> list = statusType switch
        {
            RadioStatusType.Viewers    => viewerEffect,
            RadioStatusType.Reputation => reputationEffect,
            RadioStatusType.Attention  => attentionEffect,
            RadioStatusType.Novelty    => noveltyEffect,
            _ => null
        };
        if (list == null) return 1f;
        var entry = list.Find(e => e.status == playerStatusType);
        return entry?.weight ?? 1f;
    }
}
