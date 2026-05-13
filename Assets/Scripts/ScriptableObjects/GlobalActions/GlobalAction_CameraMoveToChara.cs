using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "CameraMoveToChara", menuName = "GlobalActions/Camera/CameraMoveToChara", order = 1)]
public class GlobalAction_CameraMoveToChara : GlobalAction
{
    public EntityType targetCharacter; // 対象のキャラクター
    public float moveDuration = 1.0f;
    public Vector3 offset = new Vector3(0, 0, 0); // カメラのオフセット位置

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // カメラを対象のキャラクターに移動させる処理
        GlobalEventManager.Instance.TriggerOnCameraMoveToCharacter(targetCharacter, moveDuration, offset);
        yield return null;
    }
    
}
