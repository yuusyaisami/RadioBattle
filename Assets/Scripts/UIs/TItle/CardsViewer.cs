using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine;
public enum TitleCardType
{
    None,
    Start,
    Setting,
    Tutorial
}
public class CardsViewer : MonoBehaviour
{
    public AdvanceUIButton startCardButton;
    private Vector2 originalStartCardPosition;
    public string startCardDetailText = "Playを押すとゲームが開始されます！";
    public AdvanceUIButton settingCardButton;
    private Vector2 originalSettingCardPosition;
    public string settingCardDetailText = "設定を開きます！";
    public AdvanceUIButton tutorialCardButton;
    private Vector2 originalTutorialCardPosition;
    public string tutorialCardDetailText = "チュートリアルを開始します！";

    public TitleCardType currentCardType = TitleCardType.None;

    public RectTransform selectCardPanel;
    private RectTransform rectTransform;
    private Vector2 originalPosition;
    public AdvanceUIButton decisionButton;
    public Image decisionBackImage;
    private bool isViewing = true; // 勝手にUpdateで初期される
    public TitleUIViewer titleUIViewer;
    public TitleDialogueViewer titleDialogueViewer;
    private Tween tweenSetAnimation;
    private Tween tweenUnsetAnimation;
    public SoundEffectData setSoundEffect;
    public SoundEffectData unsetSoundEffect;
    private void Start()
    {
        // 初期位置を設定
        Interactable(false);
        rectTransform = GetComponent<RectTransform>();
        originalPosition = rectTransform.anchoredPosition;
        rectTransform.anchoredPosition = new Vector2(0, -400);

        
    }
    public void SetupCardButtons()
    {
        rectTransform.DOAnchorPos(originalPosition, 0.2f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            // 完璧に移動後初期化する
            originalStartCardPosition = startCardButton.rectTransform.anchoredPosition;
            originalSettingCardPosition = settingCardButton.rectTransform.anchoredPosition;
            originalTutorialCardPosition = tutorialCardButton.rectTransform.anchoredPosition;

            Interactable(true);

            startCardButton.AddClickListener(OnStartCardClicked);
            settingCardButton.AddClickListener(OnSettingCardClicked);
            tutorialCardButton.AddClickListener(OnTutorialCardClicked);

            decisionButton.AddClickListener(OnDecisionButtonClicked);
        });
    }

    public void Update()
    {
        if (currentCardType != TitleCardType.None && !isViewing)
        {
            decisionButton.isInteractable = true;
            isViewing = true;
            decisionButton.GetComponent<Image>().DOFade(1f, 0.2f);
            decisionBackImage.DOFade(1f, 0.2f);
        }
        if (currentCardType == TitleCardType.None && isViewing)
        {
            decisionButton.isInteractable = false;
            isViewing = false;
            decisionButton.GetComponent<Image>().DOFade(0f, 0.2f);
            decisionBackImage.DOFade(0f, 0.2f);
        }
    }

    private void OnStartCardClicked()
    {
        SetCard(TitleCardType.Start, startCardButton);
    }

    private void OnSettingCardClicked()
    {
        SetCard(TitleCardType.Setting, settingCardButton);
    }

    private void OnTutorialCardClicked()
    {
        SetCard(TitleCardType.Tutorial, tutorialCardButton);
    }

    public void SetCard(TitleCardType cardType, AdvanceUIButton button)
    {
        if (currentCardType == cardType)
        {
            titleDialogueViewer.ShowDialogue(string.Empty);
            UnSetCard(); // 解除のみ
            return;
        }
        else if (currentCardType != TitleCardType.None)
        {
            UnSetCard(); // 解除を先にする
        }

        currentCardType = cardType;
        if (tweenSetAnimation != null)
            tweenSetAnimation.Kill();

        tweenSetAnimation = button.rectTransform.DOAnchorPos(selectCardPanel.anchoredPosition, 0.2f).SetEase(Ease.OutBack).OnComplete((() =>
        {
            SoundManager.Instance.PlaySE(setSoundEffect);
            CameraManager.Instance.ShakeCamera(0.3f, 0.2f);
        }));
        titleDialogueViewer.ShowDialogue(GetCurrentCardDetailText());
    }
    public void UnSetCard(bool isAnimation = true)
    {
        if (currentCardType == TitleCardType.None)
            return;
        AdvanceUIButton currentButton = GetCurrentCardButton();
        Vector2 originalPosition = GetOriginalCardPosition(currentCardType);
        currentCardType = TitleCardType.None;

        if (tweenUnsetAnimation != null)
            tweenUnsetAnimation.Kill();

        if (isAnimation)
        {
            CameraManager.Instance.ShakeCamera(0.3f, 0.2f);
            tweenUnsetAnimation = currentButton.rectTransform.DOAnchorPos(originalPosition, 0.2f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                SoundManager.Instance.PlaySE(unsetSoundEffect);
            });
        }
        else
        {
            currentButton.rectTransform.anchoredPosition = originalPosition;
        }
    }

    public AdvanceUIButton GetCurrentCardButton()
    {
        switch (currentCardType)
        {
            case TitleCardType.Start:
                return startCardButton;
            case TitleCardType.Setting:
                return settingCardButton;
            case TitleCardType.Tutorial:
                return tutorialCardButton;
            default:
                return null;
        }
    }
    public Vector2 GetOriginalCardPosition(TitleCardType cardType)
    {
        switch (cardType)
        {
            case TitleCardType.Start:
                return originalStartCardPosition;
            case TitleCardType.Setting:
                return originalSettingCardPosition;
            case TitleCardType.Tutorial:
                return originalTutorialCardPosition;
            default:
                return Vector2.zero;
        }
    }
    public string GetCurrentCardDetailText()
    {
        switch (currentCardType)
        {
            case TitleCardType.Start:
                return startCardDetailText;
            case TitleCardType.Setting:
                return settingCardDetailText;
            case TitleCardType.Tutorial:
                return tutorialCardDetailText;
            default:
                return string.Empty;
        }
    }
    public void Interactable(bool interactable)
    {
        startCardButton.isInteractable = interactable;
        settingCardButton.isInteractable = interactable;
        tutorialCardButton.isInteractable = interactable;
    }
    public void OnDecisionButtonClicked()
    {

        TitleCardType selectedCardType = currentCardType;
        if (selectedCardType != TitleCardType.None)
        {
            // Proceed with the scene transition
            Interactable(false); // ボタンを無効化
            StartCoroutine(Easing.DelayAction(0.2f, () => UnSetCard(false)));
            titleUIViewer.MoveToScene(selectedCardType);
        }
    }
}
