using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "ShakeLight", menuName = "GlobalActions/Light/ShakeLight", order = 3)]
public class GlobalAction_ShakeLight : GlobalAction
{
    public float shakeDuration = 1.0f; // ライトの揺れの持続時間
    public float shakeMagnitude = 0.5f; // ライトの揺れの強さ

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // ライトを揺らす処理
        GlobalEventManager.Instance.TriggerOnShakeLight(shakeDuration, shakeMagnitude);

        yield return null;
    }
}
