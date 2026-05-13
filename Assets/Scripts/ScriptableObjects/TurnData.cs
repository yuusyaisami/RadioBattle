using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
// 会話の形容詞的なcardの種類
public enum AdjectiveCardType
{
    Intellectual,
    Charismatic,
    Ordinary,
    Passionate,
    Religious,
    Praising,
    Critical,
    Meta,
    Chuuni,
}
// 会話のthemeの種類
public enum ThemeType
{
    SelfIntroduction, // 自己紹介
    DailyLife, // 日常生活
    Technology, // 技術
    Politics, // 政治
    Economy, // 経済
    Environment, // 環境
    ListenerQuestion, // リスナーのお悩み相談
}
[System.Serializable]
public class ThemeAdjectiveTalkMapData
{
    [LabelText("形容詞タイプ")]
    public AdjectiveCardType adjectiveCardType;

    [LabelText("対応セリフリスト"), ListDrawerSettings(NumberOfItemsPerPage = 2, DraggableItems = false)]
    public List<TalkData> talkDataList = new List<TalkData>();
}
// themeカード x Adjectiveカードの会話内容マッピング
[System.Serializable]
public class ThemeCardMapData
{
    [LabelText("テーマカード")]
    public ThemeCardData themeCardData;
    [LabelText("形容詞別会話データ")]
    [InlineProperty] // 入れ子を一画面で展開
    public List<ThemeAdjectiveTalkMapData> adjectiveCardData;
}

// 会話のターンデータを管理するクラス
[CreateAssetMenu(fileName = "TurnData", menuName = "TurnData", order = 1)]
public class TurnData : ScriptableObject
{
                                // ターン頻出度
    [Range(0, 100), LabelText("ターン頻出度")]
    public int turnFrequency = 50;
    [LabelText("開始セリフリスト"), ListDrawerSettings(NumberOfItemsPerPage = 3, DraggableItems = false)]
    public List<TalkData> firstTalkList; // 最初のセリフリスト (お題(theme)を発言する)
                                         // themeのカードたち
    [LabelText("テーマカードx形容詞マッピング"), TableList(AlwaysExpanded = false)]
    [InlineProperty]
    public List<ThemeCardMapData> themeCardList;
    [LabelText("終了セリフリスト"), ListDrawerSettings(NumberOfItemsPerPage = 2, DraggableItems = false)]
    public List<TalkData> endTalkList; // 最後のセリフリスト (お題(theme)を発言する)



    
    public List<TalkData> GetTalkDataByAdjectiveTheme(AdjectiveCardType adjectiveCardType, ThemeCardMapData themeCardData)
    {
        // 指定された形容詞カードとテーマカードに対応するセリフデータを取得する
        foreach (ThemeAdjectiveTalkMapData adjectiveTalkMap in themeCardData.adjectiveCardData)
        {
            if (adjectiveTalkMap.adjectiveCardType == adjectiveCardType)
            {
                return adjectiveTalkMap.talkDataList;
            }
        }
        return null; // 見つからなかった場合
    }
    public List<CardData> GetRandomThemeCards(int count)
    {
        // ランダムにテーマカードを取得する
        List<CardData> randomCards = new List<CardData>();
        HashSet<int> selectedIndices = new HashSet<int>();
        while (randomCards.Count < count && selectedIndices.Count < themeCardList.Count)
        {
            int randomIndex = Random.Range(0, themeCardList.Count);
            if (!selectedIndices.Contains(randomIndex))
            {
                selectedIndices.Add(randomIndex);
                randomCards.Add(themeCardList[randomIndex].themeCardData);
            }
        }
        return randomCards;
    }
    public ThemeCardMapData GetThemeCardMapData(ThemeCardData themeCardData)
    {
        // 指定されたテーマカードに対応するマップデータを取得する
        foreach (var mapData in themeCardList)
        {
            if (mapData.themeCardData == themeCardData)
            {
                return mapData;
            }
        }
        return null; // 見つからなかった場合
    }
}
