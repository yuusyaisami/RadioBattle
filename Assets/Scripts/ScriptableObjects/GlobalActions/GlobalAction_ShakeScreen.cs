using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "ShakeScreen", menuName = "GlobalActions/ShakeScreen", order = 3)]
public class GlobalAction_ShakeScreen : GlobalAction
{
    public float shakeDuration = 1.0f; // スクリーンの揺れの持続時間
    public float shakeMagnitude = 0.5f; // スクリーンの揺れの強さ

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // スクリーンを揺らす処理
        GlobalEventManager.Instance.TriggerOnShakeScreen(shakeDuration, shakeMagnitude);

        yield return null;
    }
}