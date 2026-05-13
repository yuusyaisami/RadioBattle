using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "CameraEndVerticalOscillation", menuName = "GlobalActions/Camera/CameraEndVerticalOscillation", order = 1)]
public class GlobalAction_CameraEndVerticalOscillation : GlobalAction
{
    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // カメラの垂直振動を終了させる処理
        GlobalEventManager.Instance.TriggerOnCameraEndVerticalOscillation();
        yield return null;
    }
}
