using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "DeltaLocalLight", menuName = "GlobalActions/Light/DeltaLocalLight", order = 2)]
public class GlobalAction_DeltaLocalLight : GlobalAction
{
    public float deltaIntensity; // 変化させる明るさの量
    public float duration = 1.0f; // 明るさの変化にかかる時間

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // ローカルライトの明るさを変化させる処理
        GlobalEventManager.Instance.TriggerOnDeltaLight(deltaIntensity, duration);

        yield return null;
    }
}
