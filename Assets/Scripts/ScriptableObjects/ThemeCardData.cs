using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "ThemeCardData", menuName = "Cards/ThemeCardData", order = 2)]
public class ThemeCardData : CardData
{
    public AdjectiveCardType effectCardType; // カードの種類
    public Color cardOptionColor = Color.white; // カードのオプションカラー 白以外だったら個別指定 白だったらeffectCardTypeの色になる
}
