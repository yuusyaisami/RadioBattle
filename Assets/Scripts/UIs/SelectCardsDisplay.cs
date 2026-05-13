using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine;

public class SelectCardsDisplay : MonoBehaviour
{
    public CardDisplay AdjectiveCard; // 形容詞カードの表示
    
    public CardDisplay ThemeCard; // テーマカードの表示
    private RectTransform rectTransform;
    private bool isViewBackground = true; // 背景を表示するかどうか
    public Image backgroundImage; // 背景画像
    public AdvanceTextTypewriter naText; // な テキスト
    public float span = 30f; // カード間のスペース
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    public bool IsCardSelected(CardType cardType)
    {
        switch (cardType)
        {
            case CardType.Adjective:
                return AdjectiveCard != null;
            case CardType.Theme:
                return ThemeCard != null;
            default:
                return false;
        }
    }
    public bool SetCard(CardType cardType, CardDisplay cardData)
    {
        switch (cardType)
        {
            case CardType.Adjective:
                return SetAdjectiveCard(cardData);
            case CardType.Theme:
                return SetThemeCard(cardData);
            default:
                return false;
        }
    }
    public bool SetAdjectiveCard(CardDisplay cardData)
    {
        if (AdjectiveCard == null)
        {
            AdjectiveCard = cardData;
            AdjectiveCard.SetParentSafe(rectTransform);
            // 位置を調整
            // cardのサイズを取得
            float cardWidth = AdjectiveCard.cardName.GetRenderedTextBounds().size.x;
            AdjectiveCard.SetToPosition(new Vector2(-cardWidth / 2 - (span / 2), 0));
            GlobalEventManager.Instance.TriggerOnSetCard(AdjectiveCard?.cardData, ThemeCard?.cardData, false);
            return true;
        }
        return false;
    }
    public bool SetThemeCard(CardDisplay cardData)
    {
        if (ThemeCard == null)
        {
            ThemeCard = cardData;
            ThemeCard.SetParentSafe(rectTransform);
            // 位置を調整
            // cardのサイズを取得
            float cardWidth = ThemeCard.cardName.GetRenderedTextBounds().size.x;
            ThemeCard.SetToPosition(new Vector2(cardWidth / 2 + (span / 2), 0));
            GlobalEventManager.Instance.TriggerOnSetCard(AdjectiveCard?.cardData, ThemeCard?.cardData, false);
            return true;
        }
        return false;
    }
    public bool UnSetCard(CardType cardType)
    {
        switch (cardType)
        {
            case CardType.Adjective:
                return UnSetAdjectiveCard();
            case CardType.Theme:
                return UnSetThemeCard();
            default:
                return false;
        }
    }
    public bool UnSetAdjectiveCard()
    {
        if (AdjectiveCard != null)
        {
            AdjectiveCard = null;
            GlobalEventManager.Instance.TriggerOnSetCard(AdjectiveCard?.cardData, ThemeCard?.cardData, false);
            return true;
        }
        return false;
    }
    public bool UnSetThemeCard()
    {
        if (ThemeCard != null)
        {
            ThemeCard = null;
            GlobalEventManager.Instance.TriggerOnSetCard(AdjectiveCard?.cardData, ThemeCard?.cardData, false);
            return true;
        }
        return false;
    }
    private void Update()
    {
        if (AdjectiveCard != null || ThemeCard != null)
        {
            if (!isViewBackground)
            {
                isViewBackground = true;
                backgroundImage.DOFade(0.7f, 0.5f);
                naText.SetText("な");
            }
        }
        else
        {
            if (isViewBackground)
            {
                isViewBackground = false;
                backgroundImage.DOFade(0f, 0.5f);
                naText.SetText(" ");
            }
        }
    }
}
