using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
public enum DialogPanelType
{
    None, // 何も表示しない
    Dialogue, // ダイアログ
    AdjectiveCard, // 形容詞カード
    ThemeCard, // テーマカード
    DecisionButton // 決定ボタン
}

[System.Serializable]
public class PlayerStatusIconMapEntry
{
    public PlayerStatusType statusType;
    public Sprite icon;
}
[System.Serializable]
public class RadioStatusIconMapEntry
{
    public RadioStatusType statusType;
    public Sprite icon;
}
[System.Serializable]
public class StatusIconMap
{
    public List<PlayerStatusIconMapEntry> playerStatusIcons; // プレイヤーステータスのアイコンマップ
    public List<RadioStatusIconMapEntry> radioStatusIcons; // ラジオステータスのアイコンマップ
    public Sprite defaultIcon; // デフォルトのアイコン
    public Sprite GetDefaultIcon() => defaultIcon;
    public Sprite arrowIcon;
    public Sprite GetArrowIcon() => arrowIcon;
    public Sprite GetPlayerStatusIcon(PlayerStatusType statusType)
    {
        foreach (var entry in playerStatusIcons)
        {
            if (entry.statusType == statusType)
            {
                return entry.icon;
            }
        }
        Debug.LogWarning($"Player status icon for {statusType} not found.");
        return null;
    }
    public Sprite GetRadioStatusIcon(RadioStatusType statusType)
    {
        foreach (var entry in radioStatusIcons)
        {
            if (entry.statusType == statusType)
            {
                return entry.icon;
            }
        }
        Debug.LogWarning($"Radio status icon for {statusType} not found.");
        return null;
    }
}
public class UIManager : MonoBehaviour
{
    public static UIManager Instance; // シングルトンインスタンス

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
        originalTopPanelAnchoredPosition = TopPanelUI.anchoredPosition;
        originalBottomPanelAnchoredPosition = BottomPanelUI.anchoredPosition;
        originalLeftPanelAnchoredPosition = LeftPanelUI.anchoredPosition;
    }
    public bool isDialogue; // ダイアログがアクティブかどうか
    public bool isAdjective; // 形容詞カードがアクティブかどうか
    public bool isTheme; // テーマカードがアクティブかどうか
    public bool isDecisionButton; // 決定ボタンがアクティブかどうか
    public RectTransform uiCanvas; // UIキャンバス
    public PlayerStatusViewer playerStatusViewer; // プレイヤーステータスビューア
    public TurnAnnounceViewer turnAnnounceViewer; // ターンアナウンスビューア
    public DialogueViewer dialoguePanel; // ダイアログパネル
    public CardPanelViewer adjectiveCardPanel; // 形容詞カードパネル
    public CardPanelViewer themeCardPanel; // テーマカードパネル
    public DecisionViewer decisionButtonPanel; // 決定ボタンパネル
    public SettingViewer settingViewer; // 設定ビューア
    public AdvanceUIButton settingButton; // 設定ボタン
    public TimerViewer TimerPanel; // タイマーパネル
    public CommentViewer commentViewer; // コメントビューア
    public ResultsViewer resultsViewer; // 結果ビューア

    public Sprite defaultImage; // デフォルトのカード画像
    public StatusIconMap statusIconMap; // ステータスアイコンマップ


    public RectTransform TopPanelUI;
    public Vector2 originalTopPanelAnchoredPosition;
    public RectTransform BottomPanelUI;
    public Vector2 originalBottomPanelAnchoredPosition;
    public RectTransform LeftPanelUI;
    public Vector2 originalLeftPanelAnchoredPosition;

    private void Start()
    {
        GlobalEventManager.Instance.OnShakeScreen += ShakeUIPanel;
        settingButton.AddClickListener(ShowSettingMenu);
    }
    public void HideUI()
    {
        TopPanelUI.anchoredPosition = new Vector2(originalTopPanelAnchoredPosition.x, originalTopPanelAnchoredPosition.y + 500); // 上部パネルを非表示
        BottomPanelUI.anchoredPosition = new Vector2(originalBottomPanelAnchoredPosition.x, originalBottomPanelAnchoredPosition.y - 500); // 下部パネルを非表示
        LeftPanelUI.anchoredPosition = new Vector2(originalLeftPanelAnchoredPosition.x - 500, originalLeftPanelAnchoredPosition.y); // 左部パネルを非表示
    }
    public void ShowUI(float duration = 0.5f)
    {
        TopPanelUI.DOAnchorPos(originalTopPanelAnchoredPosition, duration).SetEase(Ease.Linear); // 上部パネルを表示
        BottomPanelUI.DOAnchorPos(originalBottomPanelAnchoredPosition, duration).SetEase(Ease.Linear); // 下部パネルを表示
        LeftPanelUI.DOAnchorPos(originalLeftPanelAnchoredPosition, duration).SetEase(Ease.Linear); // 左部パネルを表示
    }
    public void ShakeUIPanel(float duration, float power)
    {
        // UIShakeコンポーネントを取得して揺らす
        UIShake uiShake = uiCanvas.GetComponent<UIShake>();
        if (uiShake != null)
        {
            uiShake.Shake(duration, power, power);
        }
    }
    public void ShowTurnAnnounce(int turnNumber)
    {
        // ターンアナウンスを表示する
        turnAnnounceViewer.StartTurnAnnouncement(turnNumber);
    }
    public DialogPanelType currentPanelType; // 現在のパネルタイプ

    public IEnumerator ShowTalk(TalkData talkData)
    {
        // ダイアログパネルを表示する
        yield return dialoguePanel.SetDialogue(talkData);
    }

    public void HideDialoguePanel()
    {
        // ダイアログパネルを非表示にする
        dialoguePanel.HideDialoguePanel();
    }

    public void ShowCardPanels(List<CardData> adjectiveCards, List<CardData> themeCards)
    {
        // 形容詞カードとテーマカードのパネルを設定する
        adjectiveCardPanel.ShowCards(adjectiveCards);
        themeCardPanel.ShowCards(themeCards);
    }
    public void HideCardPanels()
    {
        // 形容詞カードとテーマカードのパネルを非表示にする
        adjectiveCardPanel.HideCards();
        themeCardPanel.HideCards();
    }
    public void HideSelectedCard()
    {
        // 選択されたカードを非表示にする
        adjectiveCardPanel.HideSelectedCard();
        themeCardPanel.HideSelectedCard();
    }

    public void ShowSettingMenu()
    {
        settingViewer.gameObject.SetActive(true);
        settingViewer.OpenSettingMenu(); // 設定メニューを開く
        SettingManager.Instance.OpenSettingMenu(); // 設定メニューを開く
    }
    public void HideSettingMenu()
    {
        SettingManager.Instance.CloseSettingMenu(); // 設定メニューを閉じる
        settingViewer.gameObject.SetActive(false);
    }

    public void ShowTimer()
    {
        TimerPanel.ShowTimer(); // タイマーパネルを表示する
    }
    public void HideTimer(float fadeDuration = 0f)
    {
        TimerPanel.HideTimer(fadeDuration); // タイマーを非表示にする
    }
    public void ShowCommentViewer(List<CommentData> comments)
    {
        commentViewer.StartComment(comments); // コメントビューアを表示する
    }
}
