using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class CardData : ScriptableObject
{
    public string cardName; // カードの名前 (scriptable objectの名前と同じ推奨)
    [TextArea(3, 10)]
    public string description; // カードの説明
    public int count; // カードのコスト
    public StatusEffectData statusEffectData; // ステータス効果データ
}
