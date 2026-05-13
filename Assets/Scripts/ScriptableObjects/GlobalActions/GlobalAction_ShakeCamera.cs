using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "ShakeCamera", menuName = "GlobalActions/Camera/ShakeCamera", order = 3)]
public class GlobalAction_ShakeCamera : GlobalAction
{
    public float shakeDuration = 1.0f; // カメラの揺れの持続時間
    public float shakeMagnitude = 0.5f; // カメラの揺れの強さ

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // カメラを揺らす処理
        GlobalEventManager.Instance.TriggerOnShakeCamera(shakeDuration, shakeMagnitude);

        yield return null;
    }
}
