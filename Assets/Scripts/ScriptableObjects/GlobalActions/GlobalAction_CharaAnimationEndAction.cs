using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[CreateAssetMenu(fileName = "CharaAnimationEndAction", menuName = "GlobalActions/Animation/CharaAnimationEndAction", order = 2)]
public class GlobalAction_CharaAnimationEndAction : GlobalAction
{
    public EntityType targetCharacter; // 対象のキャラクター
    public AnimationData animationData; // アニメーションデータ
    public List<GlobalAction> endGlobalActions; // アニメーション終了時に実行するグローバルアクションのリスト

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        int capturedDialogueID = dialogueViewer.DialogueID; // この瞬間のIDをキャプチャ

        GlobalEventManager.Instance.TriggerOnCharacterAnimationAndOnComplete(
            targetCharacter, animationData,
            () => dialogueViewer.StartCoroutine(ExecuteEndActions(dialogueViewer, capturedDialogueID))
        );
        yield return null;
    }

    public IEnumerator ExecuteEndActions(DialogueViewer dialogueViewer, int originDialogueID)
    {
        foreach (var action in endGlobalActions)
        {
            if (dialogueViewer.DialogueID != originDialogueID)
            {
                yield break; // IDが変わったら実行終了
            }
            yield return action.Execute(dialogueViewer);
        }
    }
}
