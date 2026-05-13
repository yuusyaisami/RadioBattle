using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// ゲームのフローを管理するクラス 
public class FlowManager : MonoBehaviour
{
    public static FlowManager Instance { get; private set; }
    public TurnData currentTurnData; // 現在のターンデータ
    private Coroutine turnCoroutine; // ターンのコルーチン
    private bool isDecision = false; // 決定状態かどうか
    private AdjectiveCardType currentAdjectiveCardType; // 現在の形容詞カードタイプ
    private ThemeCardData currentThemeCardType; // 現在のテーマカードタイプ

    public List<GlobalAction> endTurnActions;
    public float fadeOutDuration = 1.0f; // フェードアウトの持続時間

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
    }
    private void Start()
    {
        // 初期化処理
        GlobalEventManager.Instance.OnDecision += (CardData adjectiveCardData, CardData themeCardData) =>
        {
            if (adjectiveCardData is AdjectiveCardData)
            {
                // キャストする
                currentAdjectiveCardType = ((AdjectiveCardData)adjectiveCardData).adjectiveCardType;
            }
            if (themeCardData is ThemeCardData)
            {
                // キャストする
                currentThemeCardType = ((ThemeCardData)themeCardData);
            }
            isDecision = true;
        }; // 決定イベントの登録
    }
    public void StartNewTurn(TurnData turnData)
    {
        if (turnCoroutine != null)
        {
            StopCoroutine(turnCoroutine);
        }
        UIManager.Instance.playerStatusViewer.UpdateViewerStatus(false); // プレイヤーステータスビューアを更新
        GlobalEventManager.Instance.TriggerOnThemeText(" "); // テーマテキストイベントを発火
        currentTurnData = turnData;
        turnCoroutine = StartCoroutine(TurnRoutine());
    }
    public void StartNewDefinition(TurnDefinition turnDefinition)
    {
        UIManager.Instance.ShowTurnAnnounce(AllGameManager.Instance.currentTurnCount); // ターンアナウンスを表示

        List<TurnData> turnDataList = turnDefinition.GetOrderTurnDatas(); // ターンデータを取得
        StartCoroutine(definitionRoutine(turnDefinition, turnDataList)); // ターンデータのルーチンを開始

    }
    private IEnumerator definitionRoutine(TurnDefinition currentDefinition, List<TurnData> turnDataList)
    {
        foreach (var turnData in turnDataList)
        {
            Debug.Log($"Starting turn: {turnData}");
            StartNewTurn(turnData); // 新しいターンを開始
            while (turnCoroutine != null) yield return null; // ターンが終了するまで待機
        }
        GlobalEventManager.Instance.TriggerOnEndTurn(); // ターン終了イベントを発火
        
    }
    private IEnumerator TurnRoutine()
    {
        yield return ShowTalks(currentTurnData.firstTalkList); // 開始セリフを表示
        // 会話終了
        // -------------回答モード-------------
        List<CardData> adjectiveCards = PlayerManager.Instance.GetRandomAdjectiveCards(4);
        List<CardData> themeCards = currentTurnData.GetRandomThemeCards(4);
        UIManager.Instance.ShowCardPanels(adjectiveCards, themeCards); // カードパネルを表示する
        yield return new WaitForSeconds(0.5f); // 少し待機
        UIManager.Instance.ShowTimer(); // タイマーをセット (時間制限が来るとDecisionがfalseになる)
        while (!isDecision) yield return null; // 決定が行われるまで待機
        isDecision = false; // 決定状態をリセット
        // 決定が行われた後の処理s
        UIManager.Instance.HideCardPanels(); // カードパネルを非表示にする

        // cardのマップを取得
        ThemeCardMapData mapData = currentTurnData.GetThemeCardMapData(currentThemeCardType);
        List<TalkData> talkDataList = currentTurnData.GetTalkDataByAdjectiveTheme(currentAdjectiveCardType, mapData);
        // 対応したセリフデータを取得して表示
        yield return ShowTalks(talkDataList);
        // -------------ターン終了-------------
        // 最後のセリフを表示
        yield return ShowTalks(currentTurnData.endTalkList);

        // 画面を更新
        UIManager.Instance.dialoguePanel.StartGlobalActions(endTurnActions); // ターン終了時のグローバルアクションを実行
        yield return new WaitForSeconds(fadeOutDuration); // 少し待機
        turnCoroutine = null; // コルーチンをリセット
        currentTurnData = null; // 現在のターンデータをクリア
    }
    public IEnumerator TalkRoutine(TalkData talkData)
    {
        // トークの処理を実装
        yield return UIManager.Instance.ShowTalk(talkData);
    }
    public IEnumerator ShowTalks(List<TalkData> talkDataList, bool end = true)
    {
        foreach (var talkData in talkDataList)
        {
            yield return TalkRoutine(talkData);
        }
        // 全てのトークが終了したら、パネルを非表示にする endがfalseだとパネルは非表示にならない
        if (end)
            UIManager.Instance.HideDialoguePanel();
    }
}
