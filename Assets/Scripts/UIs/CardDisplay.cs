using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
[System.Serializable]
public class CardTypeMaterialColorSet
{
    public Color color;
    public BlendColorType blendType = BlendColorType.Hue;
    public AdjectiveCardType cardType;
}
public class CardDisplay : MonoBehaviour
{
    private RectTransform rectTransform; // カードのRectTransform
    public RectTransform RectTransform
    {
        get { return rectTransform; }
    }
    private Vector2 originalPosition; // 元の位置
    private Vector2 originalSize; // 元のサイズ
    public CardData cardData; // カードデータ
    public UIAnimation cardAnimation; // カードのアニメーション
    public AdvanceTextTypewriter cardName; // カードの名前表示
    private AdvanceUIButton button; // カードのボタン
    public Image cardCollider; // カードのコライダー
    public bool canSelect = true; // カードが選択可能かどうか
    public Image viewCanSelect; // 
    private Tween moveTween;

    [Header("各種cardによる色の違い")]
    private MaterialController materialController; // マテリアルコントローラー
    public List<CardTypeMaterialColorSet> cardTypeMaterialColors;

    public void FadeViewCanSelect(bool isFade)
    {
        if (viewCanSelect == null) return;
        viewCanSelect.DOFade(isFade ? 1f : 0f, 0.5f);
    }
    public AdvanceUIButton GetButton()
    {
        if (button == null)
        {
            button = GetComponent<AdvanceUIButton>();
        }
        return button;
    }
    public void SetParentSafe(Transform newParent)
    {
        var rectTransform = GetComponent<RectTransform>();
        rectTransform.SetParent(newParent, true); // UIではfalse推奨

        // 位置・サイズ・スケール補正（必要に応じて補正値調整）
        rectTransform.localScale = Vector3.one;
    }
    // カードの表示命令が入った
    public void SetCardData(CardData data)
    {
        materialController = GetComponent<MaterialController>();
        rectTransform = GetComponent<RectTransform>();
        cardData = data;
        originalPosition = rectTransform.anchoredPosition; // 元の位置を保存
        originalSize = rectTransform.sizeDelta; // 元のサイズを保存
        StartCoroutine(Easing.DelayAction(0.01f, () => cardName.SetText(cardData.cardName)));
        //cardAnimation.PlayAnimationDirect(cardData.cardImage);
        rectTransform.anchoredPosition = originalPosition; // 元の位置に設定
        if (button == null)
        {
            button = GetComponent<AdvanceUIButton>();
        }

        // 色の指定
        if (materialController != null)
        {
            Color cardColor = Color.white;
            BlendColorType blendType = BlendColorType.Hue;
            if (cardData is ThemeCardData themeCardData)
            {
                if (themeCardData.cardOptionColor != Color.white)
                {
                    cardColor = themeCardData.cardOptionColor; // 個別指定の色を使用
                }
                else
                {
                    // effectCardTypeの色を使用
                    cardColor = cardTypeMaterialColors.Find(x => x.cardType == themeCardData.effectCardType)?.color ?? Color.white;
                    blendType = cardTypeMaterialColors.Find(x => x.cardType == themeCardData.effectCardType)?.blendType ?? BlendColorType.Hue;
                }
            }
            else if (cardData is AdjectiveCardData adjectiveCardData)
            {
                // AdjectiveCardDataの場合も同様に色を取得
                cardColor = cardTypeMaterialColors.Find(x => x.cardType == adjectiveCardData.adjectiveCardType)?.color ?? Color.white;
                blendType = cardTypeMaterialColors.Find(x => x.cardType == adjectiveCardData.adjectiveCardType)?.blendType ?? BlendColorType.Hue;
            }
            StartCoroutine(Easing.DelayAction(0.01f, () => materialController.SetBlendMode(blendType, cardColor)));
        }
    }

    // cardの移動命令が入った
    public void SetToPosition(Vector2 position)
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }
        if (moveTween != null && moveTween.IsActive())
        {
            moveTween.Kill();
            moveTween = null;
        }
        rectTransform.anchoredPosition = position; // 指定された位置に移動
    }
    public void SetToPositionImmediate(Vector2 position)
    {
        // すでにTweenがあれば停止（自分のだけを止める）
        if (moveTween != null && moveTween.IsActive())
        {
            moveTween.Kill();
            moveTween = null;
        }
        gameObject.transform.position = position; // 指定された位置に即座に移動
    }
    public void SetSmoothToPosition(Vector2 position, float duration)
    {
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        // すでにTweenがあれば停止（自分のだけを止める）
        if (moveTween != null && moveTween.IsActive())
        {
            moveTween.Kill();
            moveTween = null;
        }
        moveTween = rectTransform.DOAnchorPos(position, duration)
            .SetEase(Ease.OutQuad) // Easeは好みで
            .OnComplete(() => moveTween = null);
    }
    private void Update()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }
        Vector2 textSize = cardName.GetRenderedTextBounds().size;
        if (textSize.x > 0 && rectTransform.sizeDelta.x != textSize.x)
        {
            rectTransform.sizeDelta = new Vector2(textSize.x, rectTransform.sizeDelta.y);
            cardCollider.rectTransform.sizeDelta = new Vector2(textSize.x, textSize.y);
        }
    }
}
