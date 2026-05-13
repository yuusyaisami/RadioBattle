using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class OrderTurnData
{
    public TurnData turnData; // ターンデータ
    public int order; // ターンの順番
}
[CreateAssetMenu(fileName = "TurnDefinition", menuName = "TurnDefinition", order = 1)]
public class TurnDefinition : ScriptableObject
{

    public string themeName; // theme名
    public ThemeType themeType; // themeの種類
    [Range(0, 100)]
    public int frequency = 1; // ターンの頻度。高いほど頻繁に選ばれる
    public int turnMaxCount = 3; // TurnDataが10個あったとしても、そのうち最大までしか選択されない
    public List<OrderTurnData> turnDatas; // このテーマに対するターンデータのリスト
    public int GetTurnMaxCount()
    {
        // ターンの最大数を返す
        return Mathf.Min(turnMaxCount, turnDatas.Count);
    }
    // オーダー順でランダムに取得したリストを出す
    public List<TurnData> GetOrderTurnDatas()
    {
       // 1. 全order値を一意にソート取得
        HashSet<int> orderSet = new HashSet<int>();
        foreach (var orderTurnData in turnDatas)
        {
            orderSet.Add(orderTurnData.order);
        }
        List<int> orderList = new List<int>(orderSet);
        orderList.Sort();
        
         // 2. order順に、orderごとにランダムに1つTurnDataをPick
        List<TurnData> orderedTurnDatas = new List<TurnData>();
        int maxCount = Mathf.Min(turnMaxCount, orderList.Count);
        for (int i = 0; i < maxCount; i++)
        {
            int order = orderList[i];
            TurnData td = GetRandomOrderedTurnData(order);
            if (td != null)
                orderedTurnDatas.Add(td);
        }
        return orderedTurnDatas;
    }
    public TurnData GetRandomOrderedTurnData(int order)
    {
        // 指定された順番のターンデータをランダムに取得
        List<TurnData> orderedTurnDatas = new List<TurnData>();
        foreach (var orderTurnData in turnDatas)
        {
            if (orderTurnData.order == order)
            {
                orderedTurnDatas.Add(orderTurnData.turnData);
            }
        }
        if (orderedTurnDatas.Count == 0)
        {
            return null; // 該当するターンデータがない場合
        }
        return GetRandomTurnData(orderedTurnDatas);
    }
    public TurnData GetRandomTurnData(List<TurnData> filteredTurnDatas)
    {
        float totalFrequency = 0f;
        foreach (TurnData turnData in filteredTurnDatas)
        {
            totalFrequency += turnData.turnFrequency;
        }
        float randomValue = Random.Range(0f, totalFrequency);
        float cumulativeFrequency = 0f;
        foreach (TurnData turnData in filteredTurnDatas)
        {
            cumulativeFrequency += turnData.turnFrequency;
            if (cumulativeFrequency >= randomValue)
            {
                return turnData;
            }
        }
        return null; // ここに到達することはないはず
    }
}
