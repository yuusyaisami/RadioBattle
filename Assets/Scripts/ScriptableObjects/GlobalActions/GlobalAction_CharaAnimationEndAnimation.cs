using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "CharaAnimationEndAnimation", menuName = "GlobalActions/Animation/CharaAnimationEndAnimation", order = 2)]
public class GlobalAction_CharaAnimationEndAnimation : GlobalAction
{
    public EntityType targetCharacter; // 対象のキャラクター
    public AnimationData animationData;
    public AnimationData endAnimationData; // アニメーション終了時のデータ

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        int capturedDialogueID = dialogueViewer.DialogueID; // この瞬間のIDをキャプチャ
        GlobalEventManager.Instance.TriggerOnCharacterAnimationAndOnCompleteAnimation(
            targetCharacter, animationData, endAnimationData
        );
        yield return null;
    }
}
