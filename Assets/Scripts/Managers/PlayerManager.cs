using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Sirenix.OdinInspector;
public enum EntityType
{
    Maki, // まきさん
    Sae, // さえさん
    None,
}
public enum PlayerStatusType
{
    Mental, // メンタル
    Charismatic, // カリスマ
    Intellectual, // 知的
    None, // なし
}
public enum RadioStatusType
{
    Attention, // 注目
    Novelty, // 新奇性
    Viewers, // 視聴者
    Reputation, // 評判
    None, // なし
}
public enum PlayerRadioStatusType
{
    Mental, // メンタル
    Charismatic, // カリスマ
    Intellectual, // 知的
    Attention, // 注目
    Novelty, // 新奇性
    Viewers, // 視聴者
    Reputation, // 評判
}
public class NameMap
{
    private Dictionary<EntityType, string> nameMap = new Dictionary<EntityType, string>
    {
        { EntityType.Maki, "まきさん" },
        { EntityType.Sae, "さえさん" },
        { EntityType.None, "なし" }
    };
    private Dictionary<PlayerStatusType, string> playerStatusNameMap = new Dictionary<PlayerStatusType, string>
    {
        { PlayerStatusType.Mental, "メンタル" },
        { PlayerStatusType.Charismatic, "カリスマ" },
        { PlayerStatusType.Intellectual, "知的" }
    };
    private Dictionary<RadioStatusType, string> radioStatusNameMap = new Dictionary<RadioStatusType, string>
    {
        { RadioStatusType.Attention, "注目" },
        { RadioStatusType.Novelty, "新奇性" },
        { RadioStatusType.Viewers, "視聴者" },
        { RadioStatusType.Reputation, "評判" }
    };

    public string GetName(EntityType entityType)
    {
        if (nameMap.TryGetValue(entityType, out string name))
        {
            return name;
        }
        return "Unknown";
    }
    public string GetPlayerStatusName(PlayerStatusType statusType)
    {
        if (playerStatusNameMap.TryGetValue(statusType, out string name))
        {
            return name;
        }
        return "Unknown";
    }
    public string GetRadioStatusName(RadioStatusType statusType)
    {
        if (radioStatusNameMap.TryGetValue(statusType, out string name))
        {
            return name;
        }
        return "Unknown";
    }
}


[System.Serializable]
public class PlayerStatus
{
    public PlayerStatusType statusType; // ステータスのタイプ
    public float value; // ステータスの値
    public PlayerStatus(PlayerStatusType type, float initialValue)
    {
        statusType = type;
        value = initialValue;
    }
}
[System.Serializable]
public class RadioStatus
{
    public RadioStatusType statusType; // ラジオのステータスのタイプ
    public float value; // ラジオのステータスの値
    public RadioStatus(RadioStatusType type, float initialValue)
    {
        statusType = type;
        value = initialValue;
    }
}
[System.Serializable]
public class StatusData {
    public List<PlayerStatus> playerStatuses; // プレイヤーのステータスリスト
    public List<RadioStatus> radioStatuses; // ラジオのステータスリスト (トータル)
    public List<RadioStatus> weightedRadioStatuses = new List<RadioStatus>(); // ウェイトのみでのラジオのステータスリスト
    public NameMap nameMap = new NameMap(); // 名前マップ
    public StatusData()
    {
        playerStatuses = new List<PlayerStatus>();
        // プレイヤーのステータスを初期化
        foreach (PlayerStatusType statusType in System.Enum.GetValues(typeof(PlayerStatusType)))
        {
            playerStatuses.Add(new PlayerStatus(statusType, 0f));
        }
        radioStatuses = new List<RadioStatus>();
        foreach (RadioStatusType statusType in System.Enum.GetValues(typeof(RadioStatusType)))
        {
            radioStatuses.Add(new RadioStatus(statusType, 0f));
        }
    }
    public void Initialize()
    {
        playerStatuses.Clear();
        foreach (PlayerStatusType statusType in System.Enum.GetValues(typeof(PlayerStatusType)))
        {
            playerStatuses.Add(new PlayerStatus(statusType, 0f));
        }
        radioStatuses.Clear();
        foreach (RadioStatusType statusType in System.Enum.GetValues(typeof(RadioStatusType)))
        {
            radioStatuses.Add(new RadioStatus(statusType, 0f));
        }
        weightedRadioStatuses.Clear();
        foreach (RadioStatusType statusType in System.Enum.GetValues(typeof(RadioStatusType)))
        {
            weightedRadioStatuses.Add(new RadioStatus(statusType, 0f));
        }
        nameMap = new NameMap();
    }
    public StatusData AddStatusData(StatusData deltaStatusData)
    {
        StatusData statusData = new StatusData();
        statusData.playerStatuses = new List<PlayerStatus>(playerStatuses);
        statusData.radioStatuses = new List<RadioStatus>(radioStatuses);
        // プレイヤーのステータスを追加する
        foreach (PlayerStatus playerStatus in deltaStatusData.playerStatuses)
        {
            PlayerStatus existingStatus = statusData.GetPlayerStatus(playerStatus.statusType);
            if (existingStatus != null)
            {
                existingStatus.value += playerStatus.value;
            }
            else
            {
                statusData.playerStatuses.Add(playerStatus);
            }
        }

        // ラジオのステータスを追加する
        foreach (RadioStatus radioStatus in deltaStatusData.radioStatuses)
        {
            RadioStatus existingStatus = statusData.GetRadioStatus(radioStatus.statusType);
            if (existingStatus != null)
            {
                existingStatus.value += radioStatus.value;
            }
            else
            {
                statusData.radioStatuses.Add(radioStatus);
            }
        }
        return statusData;
    }
    public RadioStatus GetRadioStatus(RadioStatusType statusType)
    {
        // ラジオのステータスを取得する
        return radioStatuses.Find(status => status.statusType == statusType);
    }
    public PlayerStatus GetPlayerStatus(PlayerStatusType statusType)
    {
        // プレイヤーのステータスを取得する
        return playerStatuses.Find(status => status.statusType == statusType);
    }
    // 引数のStatusEffectDataを適応した場合の差分を返す
    public StatusData AddtionalDeltaStatus(StatusData baseStatus, StatusEffectData adjectiveStatusEffectData, StatusEffectData themeStatusEffectData)
    {
        // ステータス効果データを追加する
        StatusData deltaStatusData = new StatusData();
        deltaStatusData.Initialize();

        // もし片方がnullだったら空のStatusEffectDataを作成する
        if (adjectiveStatusEffectData == null)
        {
            adjectiveStatusEffectData = new StatusEffectData();
            adjectiveStatusEffectData.Initialize();
        }
        if (themeStatusEffectData == null)
        {
            themeStatusEffectData = new StatusEffectData();
            themeStatusEffectData.Initialize();
        }

        // baseAmountを加算する
        ApplyBaseAmount(deltaStatusData, adjectiveStatusEffectData);
        ApplyBaseAmount(deltaStatusData, themeStatusEffectData);

        // 次に、倍率を適用する (二つのEffectDataの倍率を乗算する)
        RadioMultiplierWeightEffects radioMultiplierWeights = new RadioMultiplierWeightEffects();
        radioMultiplierWeights = RadioMultiplierWeightEffects.Multiply(adjectiveStatusEffectData.radioMultiplierWeightEffects, themeStatusEffectData.radioMultiplierWeightEffects);
        Debug.Log($"[PlayerManager] radioMultiplierWeights: {radioMultiplierWeights.viewerEffect.Count} viewer effects, {radioMultiplierWeights.reputationEffect.Count} reputation effects, {radioMultiplierWeights.attentionEffect.Count} attention effects, {radioMultiplierWeights.noveltyEffect.Count} novelty effects");
        // ラジオのステータスに倍率を適用する
        // ((今回増える量 + 既存の値) * 倍率)
        foreach (var radioStatus in deltaStatusData.radioStatuses)
        {
            foreach (var playerStatusType in Enum.GetValues(typeof(PlayerStatusType)))
            {
                float m = radioMultiplierWeights.GetWeight(radioStatus.statusType, (PlayerStatusType)playerStatusType);

                // 「デフォルト=1は無影響」という設計なら、(m-1)だけを使う
                if (Mathf.Approximately(m, 1f)) continue;

                float deltaPart = deltaStatusData.GetPlayerStatus((PlayerStatusType)playerStatusType)?.value ?? 0f;
                float basePart  = PlayerManager.Instance.playerStatusData.GetPlayerStatus((PlayerStatusType)playerStatusType)?.value ?? 0f;

                float deltaP = deltaPart + basePart;     // (2 + 1) = 3
                float extra  = deltaP * m;               // 3 * 2 = 6

                if (Mathf.Approximately(extra, 0f)) continue;

                radioStatus.value += extra;
                Debug.Log($"[PlayerManager] {playerStatusType.ToString()}: {deltaPart} + {basePart} x {(m)} (extra: {extra})");

                var wr = deltaStatusData.weightedRadioStatuses
                             .Find(s => s.statusType == radioStatus.statusType);
                if (wr != null) wr.value += extra;
            }
        }


        // 今回増える(Radio, Player)statusの差分を返す
        return deltaStatusData;
    }

    // targetDataにbaseAmountを適用する
    private void ApplyBaseAmount(StatusData targetData, StatusEffectData statuses)
    {
        // プレイヤーのステータスにbaseAmountを適用する
        foreach (var effect in statuses.playerEffects)
        {
            PlayerStatus playerStatus = targetData.GetPlayerStatus(effect.status);
            if (playerStatus != null)
            {
                playerStatus.value += effect.baseAmount; // baseAmountを加算
            }
            else
            {
                // 存在しない場合は新しく追加
                targetData.playerStatuses.Add(new PlayerStatus(effect.status, effect.baseAmount));
            }
        }
        // ラジオのステータスにbaseAmountを適用する
        foreach (var effect in statuses.radioEffects)
        {
            RadioStatus radioStatus = targetData.GetRadioStatus(effect.status);
            if (radioStatus != null)
            {
                radioStatus.value += effect.baseAmount; // baseAmountを加算
            }
            else
            {
                // 存在しない場合は新しく追加
                targetData.radioStatuses.Add(new RadioStatus(effect.status, effect.baseAmount));
            }
        }
    }
}
public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        List<CardData> adjectiveCards = new List<CardData>();
        // 形容詞カードの初期化
        foreach (var card in adjectiveCardDataBased)
        {
            // 完全なコピーを作成
            CardData copiedCard = ScriptableObject.Instantiate(card);
            adjectiveCards.Add(copiedCard);
        }
        this.adjectiveCards = adjectiveCards; // コピーした形容詞カードを設定
    }
    public NameMap nameMap = new NameMap(); // 名前マップ
    public Transform playerPosition; // プレイヤーの位置
    public Transform narratorPosition; // ナレーターの位置

    public StatusData playerStatusData;
    public StatusData lastPlayerStatusDeltaData;
    public MultiplierCurveSetting ViewerCurve; // 視聴者数の増加曲線設定
    public MultiplierCurveSetting AttentionCurve; // 注目度の増加曲線設定
    public MultiplierCurveSetting NoveltyCurve; // 新奇性の増加曲線設定
    public MultiplierCurveSetting ReputationCurve; // 評判の増加曲線設定

    public DeltaStatusStructureData lastDeltaStatusStructureData; // 最後に計算した差分のステータス構造体データ

    public float decisionTime = 0f; // 早いほどスコアにFactorがかかる
    public float decisionTimeFactor = 1.5f; // 決定時間の係数

    private List<CardData> adjectiveCards; // 形容詞カードのリスト
    public List<CardData> adjectiveCardDataBased;
    public List<CardData> GetAdjectiveCards()
    {
        return adjectiveCards;
    }
    public void CalRemoveCard(CardData adjectiveCardData)
    {
        adjectiveCardData.count--;
        if (adjectiveCardData.count <= 0)
            adjectiveCards.Remove(adjectiveCardData);
    }
    public List<CardData> GetRandomAdjectiveCards(int count)
    {
        List<CardData> randomCards = new List<CardData>();
        // ランダムにカードを選択 (選択のみで、削除はしないが、選択したカードは重複しない)
        HashSet<int> selectedIndices = new HashSet<int>();
        while (randomCards.Count < count && selectedIndices.Count < adjectiveCards.Count)
        {
            int randomIndex = UnityEngine.Random.Range(0, adjectiveCards.Count);
            if (!selectedIndices.Contains(randomIndex))
            {
                selectedIndices.Add(randomIndex);
                randomCards.Add(adjectiveCards[randomIndex]);
            }
        }
        return randomCards;
    }
    public bool CheckMental(float mentalValue)
    {
        // プレイヤーのメンタルステータスをチェック
        return playerStatusData.GetPlayerStatus(PlayerStatusType.Mental)?.value >= mentalValue;
    }
    public void AddStatus(StatusEffectData adjectiveStatusEffectData, StatusEffectData themeStatusEffectData)
    {
        Debug.Log($"Intelictual Status Before: {adjectiveStatusEffectData.GetPlayerEffect(PlayerStatusType.Intellectual)?.baseAmount}");
        StatusData delta = CalDeltaStatus(adjectiveStatusEffectData, themeStatusEffectData);
        // デバッグ用に保存しておく
        lastPlayerStatusDeltaData = delta;

        lastDeltaStatusStructureData = CalDeltaViewer(delta);
        float deltaViewers = lastDeltaStatusStructureData.deltaTotalViewers; // 差分の視聴者数を計算
        if (delta.GetRadioStatus(RadioStatusType.Viewers) != null)
        {
            delta.GetRadioStatus(RadioStatusType.Viewers).value = 0f; // CalDeltaViewerで計算済みなので、0にする
        }
        Debug.Log($"[PlayerManager] delta.GetPlayerStatus(PlayerStatusType.Intellectual).value: {delta.GetPlayerStatus(PlayerStatusType.Intellectual)?.value}");
        // ステータスを計算して適応する
        playerStatusData = playerStatusData.AddStatusData(delta); // 差分を加算して返す
        // 視聴者数を更新する
        playerStatusData.GetRadioStatus(RadioStatusType.Viewers).value += deltaViewers; // 視聴者数を加算する
        // ステータスの更新イベントを発行する
        Debug.Log($"Player Status Updated: {playerStatusData.GetRadioStatus(RadioStatusType.Viewers).value} viewers");

    }
    public StatusData CalDeltaStatus(StatusEffectData adjectiveStatusEffectData, StatusEffectData themeStatusEffectData)
    {
        // ステータス効果データを適応して、差分を計算する
        return playerStatusData.AddtionalDeltaStatus(PlayerManager.Instance.playerStatusData, adjectiveStatusEffectData, themeStatusEffectData);
    }
    public DeltaStatusStructureData CalDeltaViewer(StatusData deltaStatusData)
    {
        DeltaStatusStructureData deltaStatus = new DeltaStatusStructureData();
        // ステータス取得
        float deltaViewers = deltaStatusData.GetRadioStatus(RadioStatusType.Viewers)?.value ?? 0f; // 差分の視聴者数
        deltaViewers = ViewerCurve.Evaluate(deltaViewers); // 視聴者数の増加曲線を適用
        Debug.Log($"[PlayerManager] deltaViewers: {playerStatusData.GetRadioStatus(RadioStatusType.Viewers)?.value}");
        float baseViewers = ViewerCurve.Evaluate(playerStatusData.GetRadioStatus(RadioStatusType.Viewers).value) * playerStatusData.GetRadioStatus(RadioStatusType.Viewers)?.value ?? 1f; // 基本視聴者数

        float attentionValue = playerStatusData.GetRadioStatus(RadioStatusType.Attention).value + deltaStatusData.GetRadioStatus(RadioStatusType.Attention).value;
        float noveltyValue = playerStatusData.GetRadioStatus(RadioStatusType.Novelty).value + deltaStatusData.GetRadioStatus(RadioStatusType.Novelty).value;
        float reputationValue = playerStatusData.GetRadioStatus(RadioStatusType.Reputation).value + deltaStatusData.GetRadioStatus(RadioStatusType.Reputation).value;

        // ---- 曲線倍率の取得 ----
        float attentionMultiplier = AttentionCurve.Evaluate(attentionValue);    // 注目度の安定倍率
        float noveltyMultiplier = NoveltyCurve.Evaluate(noveltyValue);         // 新奇性のバイラル倍率
        float reputationMultiplier = ReputationCurve.Evaluate(reputationValue); // 評判の補正

        // ---- 安定した注目度の増分 ----
        // baseViewers / 評判補正 × 注目度倍率 × 0.5f
        float attentionIncrease = CalAttentionDelta(baseViewers, reputationMultiplier, attentionMultiplier);

        // ---- 新奇性によるランダム増分 ----
        // baseViewers / 3 × [新奇性倍率 ±0.5fランダム]
        float noveltyRandom = Mathf.Max(0f, UnityEngine.Random.Range(Mathf.Max(noveltyMultiplier - 0.5f, 0f), noveltyMultiplier + 0.5f));
        float noveltyIncrease = CalNoveltyDelta(baseViewers, noveltyRandom);

        // ---- 回答時間によるボーナス ----
        float decisionBonus = CalDecisionDelta(baseViewers, decisionTime, decisionTimeFactor);

        // ---- 合計 ----
        float total = (deltaViewers + attentionIncrease + noveltyIncrease) * decisionBonus;

        // 視聴者数はマイナスにならないように
        deltaStatus.deltaTotalViewers = Mathf.Max(0f, total);
        // multiplerを適応
        deltaStatus.reputationMultiplier = reputationMultiplier;
        deltaStatus.attentionMultiplier = attentionMultiplier;
        deltaStatus.noveltyMultiplier = noveltyMultiplier;


        // 基本視聴者数
        deltaStatus.baseViewers = baseViewers;
        deltaStatus.deltaAttention = attentionIncrease;
        deltaStatus.deltaNovelty = noveltyIncrease;
        deltaStatus.decisionBonus = decisionBonus;
        deltaStatus.factorNoveltyMultiplier = noveltyRandom;

        return deltaStatus;
    }
    public float CalAttentionDelta(float baseViewers, float reputationMultiplier, float attentionMultiplier)
    {
        // 基本視聴者数 / 評判補正 × 注目度倍率 × 0.5f
        if (reputationMultiplier > 0f)
            return (baseViewers * reputationMultiplier) * attentionMultiplier;
        else
            return 0f;
    }
    public float CalNoveltyDelta(float baseViewers, float noveltyRandomMultiplier)
    {
        // 基本視聴者数 / 3 × [新奇性倍率 ±0.5fランダム]
        return baseViewers * Mathf.Max(0f, noveltyRandomMultiplier);
    }
    public float CalDecisionDelta(float baseViewers, float decisionTime, float decisionTimeFactor)
    {
        // 基本視聴者数 / 3 × [新奇性倍率 ±0.5fランダム]
        float decisionBonus = 1f;
        if (decisionTime > 0f)
            decisionBonus = Mathf.Lerp(1f, decisionTimeFactor, decisionTime); // 早いほど1に近づく
        return decisionBonus;
    }

}
[System.Serializable]
public class DeltaStatusStructureData
{

    public float baseViewers;
    public float reputationMultiplier;
    public float attentionMultiplier;
    public float noveltyMultiplier;
    public float factorNoveltyMultiplier;

    public float decisionBonus;

    public float deltaTotalViewers;
    public float deltaAttention;
    public float deltaNovelty;

}
