using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DecisionViewer : MonoBehaviour
{
    public CardPanelViewer adjectiveCardPanelViewer; // 形容詞カードパネルビューア
    public CardPanelViewer themeCardPanelViewer; // テーマカードパネルビューア
    public Vector2 originalCardPanelPosition; // カードパネルの元の位置
    private Vector2 hideCardPanelPosition; // カードパネルを非表示にする位置
    public RectTransform decisionPanel; // 決定パネルのRectTransform
    public AdvanceUIButton decisionButton; // 決定ボタン
    private AdvanceUIButtonAnimation decisionButtonAnimation; // 決定ボタンのアニメーション
    public AdvanceTextTypewriter cantDecisionText; // 決定できない時のテキスト

    public SoundEffectData decisionButtonSoundData; // 決定ボタンの効果音データ
    public bool isDecisionButtonEnabled = false; // 決定ボタンの有効状態
    private void Awake()
    {
        if (adjectiveCardPanelViewer == null || themeCardPanelViewer == null || decisionButton == null)
        {
            Debug.LogError("DecisionViewer requires adjectiveCardPanelViewer, themeCardPanelViewer, and decisionButton to be set.");
            return;
        }
        if (decisionPanel == null)
        {
            decisionPanel = GetComponent<RectTransform>();
        }
        originalCardPanelPosition = decisionPanel.anchoredPosition;
        hideCardPanelPosition = new Vector2(10000, 10000);
    }
    private void Start()
    {
        // 初期化処理
        decisionButtonAnimation = decisionButton.GetComponent<AdvanceUIButtonAnimation>();
        decisionButton.AddClickListener(OnDecisionButtonClicked);
        StartCoroutine(UpdateEnableCheck()); // ボタンの有効状態を更新するコルーチンを開始
        decisionButtonAnimation.StartFade(isDecisionButtonEnabled ? 1f : 0f, 0.5f); // ボタンのフェードを開始
        decisionPanel.anchoredPosition = originalCardPanelPosition; // パネルを表示位置に戻す
    }
    public void Decision()
    {
        OnDecisionButtonClicked(); // 決定ボタンがクリックされたときの処理を呼び出す
    }
    private void OnDecisionButtonClicked()
    {
        // 決定ボタンがクリックされたときの処理
        CardData adjectiveCardData = adjectiveCardPanelViewer.GetSelectedCardData();
        CardData themeCardData = themeCardPanelViewer.GetSelectedCardData();
        if (adjectiveCardData == null || themeCardData == null)
        {
            Debug.LogWarning("Both adjective and theme cards must be selected to make a decision.");
            return;
        }
    

        // 二つの必要メンタル数を取得する
        float adjectiveMentalCost = -adjectiveCardData?.statusEffectData.GetPlayerEffect(PlayerStatusType.Mental)?.baseAmount ?? 0f;
        float themeMentalCost = -themeCardData?.statusEffectData.GetPlayerEffect(PlayerStatusType.Mental)?.baseAmount ?? 0f;
        if (adjectiveCardData != null && themeCardData != null && PlayerManager.Instance.CheckMental(adjectiveMentalCost + themeMentalCost))
        {
            // 決定した時の時間を取得する
            (float decisionTime, float startTime) = UIManager.Instance.TimerPanel.GetRemainingTime();
            PlayerManager.Instance.decisionTime = decisionTime / startTime; // 早い(1) ~ 遅い(0)
            UIManager.Instance.HideTimer(2f); // タイマーを非表示にする
            
            // 決定ボタンの効果音を再生
            GlobalEventManager.Instance.TriggerOnPlaySoundEffect(decisionButtonSoundData);
            adjectiveCardPanelViewer.HideSelectedCard(); // 形容詞カードの選択を解除
            themeCardPanelViewer.HideSelectedCard(); // テーマカードの選択を解除
                                                     // PlayerManagerに計算を依頼
            PlayerManager.Instance.CalRemoveCard(adjectiveCardData); // 形容詞カードを使用
            PlayerManager.Instance.AddStatus(adjectiveCardData.statusEffectData, themeCardData.statusEffectData); // ステータスを更新
            UIManager.Instance.playerStatusViewer.UpdateViewerStatus(); // プレイヤーステータスビューアを更新
            GlobalEventManager.Instance.TriggerDecision(adjectiveCardData, themeCardData); // 決定イベントを発火
                                                                                           // 現在のカードの描写をオフにする
            cantDecisionText.SetText(" "); // 決定できない時のテキストをクリア
        }
        else
        {
            cantDecisionText.SetText("メンタルが足りません。");
        }
    }
    // 二つのビュアーで、カードが選択されている状態だったら、ボタンの入力を有効にする
    public IEnumerator UpdateEnableCheck()
    {
        while (true)
        {
            bool isAdjectiveSelected = adjectiveCardPanelViewer.IsCardSelected();
            bool isThemeSelected = themeCardPanelViewer.IsCardSelected();
            decisionButton.isInteractable = isAdjectiveSelected && isThemeSelected; // 両方のカードが選択されている場合のみ有効化
            if (isDecisionButtonEnabled != decisionButton.isInteractable)
            {
                // ボタンの有効状態が変わった場合、アニメーションを更新
                isDecisionButtonEnabled = decisionButton.isInteractable;
                decisionButtonAnimation.StartFade(isDecisionButtonEnabled ? 1f : 0f, 0.5f); // ボタンのフェードを開始
            }
            yield return null; // 次のフレームまで待機
        }
    }
}
