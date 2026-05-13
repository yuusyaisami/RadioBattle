using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using DG.Tweening;
using Unity.VisualScripting;
public class DialogueViewer : MonoBehaviour
{
    public EntityType characterName; // キャラクター名
    public GlobalAction_CameraMoveToChara cameraMoveMakiAction; // カメラ移動アクション
    public GlobalAction_CameraMoveToChara cameraMoveSaeAction; // カメラ移動アクション
    public GlobalAction_ZoomCamera zoomCameraCharaAction; // カメラズームアクション
    public string dialogueText; // セリフテキスト
    private TalkData currentTalkData; // 現在のセリフデータ
    public AdvanceText character; // タイプライターエフェクト用のコンポーネント
    public AdvanceTextTypewriter dialogue; // タイプライターエフェクト用のコンポーネント
    public UIAnimation nextIcon; // 次のセリフへ進むアイコン
    public int DialogueID = 0; // 会話ごとにカウントアップ
    private Coroutine currentGlobalActionCoroutine; // 現在実行中のコルーチン
    public RectTransform dialoguePanel; // ダイアログパネルのRectTransform
    public Image backgroundImage; // ダイアログパネルの背景画像
    public float backgroundAlpha = 0.5f; // 背景の透明度
    public Vector2 originalDialoguePanelPosition; // ダイアログパネルのオリジナル位置
    public Vector2 hideDialoguePanelPosition; // ダイアログパネルを非表示にする位置

    private bool isTyping = false; // タイピング中かどうか
    public bool isViewer = false;
    private void Awake()
    {
        if (dialoguePanel == null)
        {
            dialoguePanel = GetComponent<RectTransform>();
        }
        originalDialoguePanelPosition = dialoguePanel.anchoredPosition;
        hideDialoguePanelPosition = new Vector2(10000, 10000);
    }
    public void Start()
    {
        // 初期化処理
        if (character == null)
        {
            character = GetComponent<AdvanceText>();
            if (character == null)
            {
                Debug.LogError("DialogueViewer requires an AdvanceText component for character display.");
            }
        }
        hideDialoguePanelPosition = new Vector2(10000, 10000);

    }
        // 初期化処理
        // セリフを設定するメソッド
    public IEnumerator SetDialogue(TalkData talkData)
    {
        DialogueID++;
        currentTalkData = talkData;
        characterName = talkData.entityType;
        dialogueText = talkData.dialogueText;
        if (!isViewer)
        {
            dialoguePanel.anchoredPosition = originalDialoguePanelPosition; // パネルを表示位置に戻す
            backgroundImage.DOFade(backgroundAlpha, 0.2f); // 背景の透明度を設定
            isViewer = true; // ビューアを有効にする
        }
        yield return UpdateDialogueDisplay();
    }
    public void HideDialoguePanel()
    {
        if (isViewer)
        {
            dialoguePanel.anchoredPosition = hideDialoguePanelPosition; // パネルを非表示位置に移動
            backgroundImage.DOFade(0f, 0.2f); // 背景の透明度を0にする
            isViewer = false; // ビューアを無効にする
        }
    }
    // セリフの表示を更新するメソッド
    private IEnumerator UpdateDialogueDisplay()
    {

        switch (currentTalkData.entityType)
        {
            case EntityType.Maki:
                character.SetText($"まき");

                break;
            case EntityType.Sae:
                character.SetText($"さえ");
                break;
            default:
                character.SetText($"");
                break;
        }
        // dialogue(AdvanceTextTypewriter)の設定を行う
        dialogue.letterDelay = currentTalkData.dialogueSpeed;
        dialogue.appearOffset = currentTalkData.dialogueInitPosition;
        if (currentTalkData.dialogueSizeFactor <= 0)
            dialogue.SetFontSizeFactor(currentTalkData.dialogueSizeFactor);
        dialogue.SetTextPosition(currentTalkData.textPositionType);

        // GlobalActionsの実行
        // 楽々追加のオプションを含める
        List<GlobalAction> startActions = new List<GlobalAction>(currentTalkData.startGlobalActions);
        if (currentTalkData.isMoveCameraToCharacter)
        {
            if (characterName == EntityType.Maki)
            {
                // 先頭に追加
                startActions.Insert(0, cameraMoveMakiAction);
            }
            else if (characterName == EntityType.Sae)
            {
                // 先頭に追加
                startActions.Insert(0, cameraMoveSaeAction);
            }
        }
        if (currentTalkData.isForcusOnCharacter)
        {
            startActions.Insert(0, zoomCameraCharaAction); // カメラズームアクションを先頭に追加
        }

        StartGlobalActions(startActions);
        if (currentTalkData.commentDefinitions != null && currentTalkData.commentDefinitions.comments != null && currentTalkData.commentDefinitions.comments.Count > 0)
            UIManager.Instance.ShowCommentViewer(currentTalkData.commentDefinitions.comments); // コメントビューアを表示
        if (currentTalkData.commentDataList != null && currentTalkData.commentDataList.Count > 0)
            UIManager.Instance.ShowCommentViewer(currentTalkData.commentDataList); // 特定のコメントを表示
        // セリフの表示を更新
        isTyping = true;
        yield return new WaitForSeconds(currentTalkData.delayTalk);
        dialogue.SetTextInAction($"{dialogueText}", () => isTyping = false, () => GlobalEventManager.Instance.TriggerOnTalkVoice(currentTalkData.entityType));
        while (isTyping)
        {
            yield return null;
            if (InputManager.Instance.IsClickUpDialogue() && !SettingManager.Instance.isOpenSettingMenu)
            {
                isTyping = false;
                dialogue.SetTextImmediate($"{dialogueText}");
            }
        }
        dialogue.ResetCoroutines();
        isTyping = false;
        // セリフの表示が完了したら、エンドアクションを実行
        StartGlobalActions(currentTalkData.endGlobalActions);
        nextIcon.gameObject.SetActive(true);
        nextIcon.RandomPlayAnimation();
        // 次のセリフへ進むための入力待ち
        bool isInput = false;
        while (!isInput)
        {
            yield return null;
            if (InputManager.Instance.IsClickUpDialogue() && !SettingManager.Instance.isOpenSettingMenu)
            {
                isInput = true;
            }
        }
        StartGlobalActions(currentTalkData.nextGlobalActions); // 次のセリフに移る前のグローバルアクションを実行
        nextIcon.StopCurrentAnimation();
        nextIcon.gameObject.SetActive(false);
    }
    public void StartGlobalActions(List<GlobalAction> actions)
    {
        if (actions == null || actions.Count == 0) return;
        if (currentGlobalActionCoroutine != null)
        {
            StopCoroutine(currentGlobalActionCoroutine);
        }
        currentGlobalActionCoroutine = StartCoroutine(ExecuteGlobalActions(actions));
    }
    // グローバルアクションを実行するメソッド
    private IEnumerator ExecuteGlobalActions(List<GlobalAction> actions)
    {
        foreach (var action in actions)
        {
            if (action == null) continue;
            // Executeメソッドを呼び出してアクションを実行
            yield return action.Execute(this);
        }
    }
}
