using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "CharaAnimation", menuName = "GlobalActions/Animation/CharaAnimation", order = 1)]
public class GlobalAction_CharaAnimation : GlobalAction
{
    public EntityType targetCharacter; // 対象のキャラクター
    public AnimationData animationData; // アニメーションデータ

    public override IEnumerator Execute(DialogueViewer dialogueViewer = null)
    {
        // キャラクターのアニメーションを再生する処理
        GlobalEventManager.Instance.TriggerOnCharacterAnimation(targetCharacter, animationData);
        yield return null;
    }
}
