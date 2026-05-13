using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public enum CardType
{
    Adjective, // 形容詞カード
    Theme, // テーマカード
    DecisionButton // 決定ボタンカード
}
public class CardPanelViewer : MonoBehaviour
{
    public CardType cardType;
    public RectTransform cardPanel; // カードパネルのTransform
    private Vector2 originalCardPanelPosition; // カードパネルのオリジナル位置
    private Vector2 hideCardPanelPosition; // カードパネルを非表示にする位置
    public SelectCardsDisplay selectCardsDisplay; // 選択カードの表示
    public CardDetailDisplay cardDetailDisplay; // カード詳細の表示
    public int cardCount; // 表示するカードの数
    public float cardSpacing = 10f; // カード間のスペース
    public List<CardData> cardDataList; // カードデータのリスト
    public CardDisplay cardDisplayPrefab; // カード表示のプレハブ
    public List<CardDisplay> cardDisplays; // カード表示のリスト
    public CardData selectedCardData; // 現在のカードデータ
    public CardData GetSelectedCardData() => selectedCardData;
    public bool IsCardSelected() => selectedCardData != null;

    private void Awake()
    {
        if (cardPanel == null)
        {
            cardPanel = GetComponent<RectTransform>();
        }
        originalCardPanelPosition = cardPanel.anchoredPosition;
        hideCardPanelPosition = new Vector2(10000, 10000);
    }
    public void ShowCards(List<CardData> cards)
    {
        if (cardPanel == null)
        {
            cardPanel = GetComponent<RectTransform>();
        }
        // オリジナル位置に移動
        cardPanel.anchoredPosition = originalCardPanelPosition;
        // 既存のカードをクリア
        ClearCards();
        cardDataList = cards;
        cardCount = cardDataList.Count;
        // cardを生成する
        if (cardCount != 0)
        {
            for (int i = 0; i < cardCount; i++)
            {
                int capturedIndex = i; // ローカル変数にキャプチャ
                CardDisplay cardDisplay = Instantiate(cardDisplayPrefab, cardPanel);
                cardDisplay.SetCardData(cardDataList[i]);
                cardDisplay.GetButton().AddClickListener(() => SelectCard(cardDataList[capturedIndex]));
                cardDisplay.GetButton().AddRightClickListener(() => ShowCardDetail(cardDataList[capturedIndex]));
                cardDisplays.Add(cardDisplay);
            }
        }
        
        // cardを更新する
        UpdateCardPanel();
    }
    public void HideCards()
    {
        // カードパネルをスクリーン外に移動
        cardPanel.anchoredPosition = hideCardPanelPosition;
        ClearCards();
    }
    public void HideSelectedCard()
    {
        ClearCards(); // 選択されたカードをクリア
        cardDetailDisplay.SetCardData(null); // カードの詳細を非表示にする
    }
    public void ShowCardDetail(CardData cardData)
    {
        cardDetailDisplay.SetCardData(cardData);
    }
    // カードを選択する (UnityのUIイベントから呼び出される)
    public void SelectCard(CardData cardData)
    {
        float mentalCost = -cardData.statusEffectData.GetPlayerEffect(PlayerStatusType.Mental)?.baseAmount ?? 0f;
        if (!PlayerManager.Instance.CheckMental(mentalCost))
        {
            cardDetailDisplay.SetCardData(cardData); // カードの詳細を表示
            return;
        }
        // すでに選択されている場合は逆に選択解除する
        if (selectedCardData != null)
        {
            if (selectedCardData == cardData)
            {
                DeselectCard();
                return;
            }
            else
            {
                DeselectCard(false); // 既存の選択を解除
                StartCoroutine(Easing.DelayFrameAction(3, () => SelectCard(cardData))); // 新しいカードを選択
                return;
            }
        }

        // 一致するCardDisplayを探す
        CardDisplay cardDisplay = cardDisplays.Find(cd => cd.cardData == cardData);
        if (selectCardsDisplay != null && selectCardsDisplay.SetCard(cardType, cardDisplay))
        {
            // 親を変える
            cardDisplay.SetParentSafe(selectCardsDisplay.transform);
            selectedCardData = cardData;

            cardDetailDisplay.SetCardData(cardData); // カードの詳細を表示
        }
        UpdateCardPanel(true); // スムーズな移動を適用
    }
    // ランダムでカードを選ぶ (Timeオーバー時など)
    public void RandomSelectCard()
    {
        if (cardDataList.Count == 0) return; // カードがない場合は何もしない
        if (selectCardsDisplay != null && selectCardsDisplay.IsCardSelected(cardType))
        {
            // すでにカードが選択されている場合は何もしない
            return;
        }
        // メンタルが足りているカードをフィルタリング
        List<CardData> validCards = new List<CardData>();
        foreach (var cardData in cardDataList)
        {
            float mentalCost = -cardData.statusEffectData.GetPlayerEffect(PlayerStatusType.Mental)?.baseAmount ?? 0f;
            if (PlayerManager.Instance.CheckMental(mentalCost))
            {
                validCards.Add(cardData);
            }
        }
        if (validCards.Count == 0) return; // 有効なカードがない場合は何もしない
        int randomIndex = Random.Range(0, validCards.Count);
        SelectCard(validCards[randomIndex]); // ランダムに選択
        UpdateCardPanel(true); // スムーズな移動を適用
    }
    // カードを選択解除する
    public void DeselectCard(bool isUpdate = true)
    {
        if (selectCardsDisplay != null)
        {
            if (!selectCardsDisplay.UnSetCard(cardType))
            {
                Debug.LogWarning("No card to deselect.");
            }
            // 現在選択中のCardDisplayを取得
            CardDisplay cardDisplay = cardDisplays.Find(cd => cd.cardData == selectedCardData);
            // 親を戻す
            if (cardDisplay != null)
            {
                cardDisplay.SetParentSafe(cardPanel);
            }
            selectedCardData = null;
        }
        if (isUpdate)
            UpdateCardPanel(false);
    }

    private void UpdateCardPanel(bool isSmoothMove = false)
    {
        if (selectCardsDisplay != null)
        {
            foreach (var cardDisplay in cardDisplays)
            {
                if (cardDisplay == null) continue; // Nullチェック
                if (cardDisplay.cardData != selectedCardData)
                {
                    cardDisplay.FadeViewCanSelect(true); // 選択不可能なカードはフェードアウト
                }
            }
        }
        else
        {
            foreach (var cardDisplay in cardDisplays)
            {
                if (cardDisplay == null) continue; // Nullチェック
                cardDisplay.FadeViewCanSelect(false); // 選択可能なカードはフェードイン
            }
        }

        // メンタルが足りていないカードはAdvanceTextTypewriterの色を変える
        foreach (var cardDisplay in cardDisplays)
        {
            float mentalCost = -cardDisplay.cardData.statusEffectData.GetPlayerEffect(PlayerStatusType.Mental)?.baseAmount ?? 0f;
            if (!PlayerManager.Instance.CheckMental(mentalCost))
            {
                cardDisplay.cardName.SetColor(new Color(0.5f, 0.5f, 0.5f)); // 色をグレーに変更
            }
        }

        // カードパネルの更新処理
        // 座標を計算 (cardPanelのサイズに基づいて)
        float panelWidth = cardPanel.rect.width;
        float cardWidth = cardDisplayPrefab.GetComponent<RectTransform>().rect.width;
        float spacing = 20f; // カード間のスペース（ピクセル）

        // カード全体の横幅
        float totalWidth = 0f;
        if(selectedCardData == null)
        {
            totalWidth = cardCount * cardWidth + (cardCount - 1) * spacing;
        }
        else
        {
            totalWidth = (cardCount - 1) * cardWidth + (cardCount - 1) * spacing; // 選択されたカードを除外
        }

        // 左端基準（pivotが中央の場合）
        float startX = -totalWidth / 2f + cardWidth / 2f;
        float c = 0;
        for (int i = 0; i < cardDisplays.Count; i++)
        {
            if (selectedCardData != null && cardDisplays[i].cardData == selectedCardData)
            {
                continue; // 選択されたカードはスキップ
            }
            var cardDisplay = cardDisplays[i];
            if (isSmoothMove)
            {
                cardDisplay.SetSmoothToPosition(new Vector2(startX + c * (cardWidth + spacing), 0), 0.5f);
            }
            else
            {
                cardDisplay.SetToPosition(new Vector2(startX + c * (cardWidth + spacing), 0));
            }
            c++; // 選択されたカードを除外したカウント
        }
    }
    public void ClearCards()
    {
        selectCardsDisplay?.UnSetCard(cardType); // 選択カードの表示をクリア
        selectedCardData = null;
        cardDataList.Clear();
        cardCount = 0;
        for(int i = cardDisplays.Count - 1; i >= 0; i--)
        {
            cardDisplays[i].GetButton().RemoveAllListeners(); // クリックリスナーを削除
            Destroy(cardDisplays[i].gameObject);
        }
        cardDisplays.Clear();
        UpdateCardPanel();
    }
}
