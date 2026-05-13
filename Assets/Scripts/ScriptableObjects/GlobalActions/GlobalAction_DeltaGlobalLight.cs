using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "DeltaGlobalLight", menuName = "GlobalActions/Light/DeltaGlobalLight", order = 2)]
public class GlobalAction_DeltaGlobalLight : GlobalAction
{
    public float deltaIntensity; // 変化させる明るさの量
    public float duration = 1.0f; // 明るさの変化にかかる時間

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // グローバルライトの明るさを変化させる処理
        GlobalEventManager.Instance.TriggerOnGlobalLightDelta(deltaIntensity, duration);

        yield return null;
    }
}

        