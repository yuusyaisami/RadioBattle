using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Wait", menuName = "GlobalActions/Wait", order = 3)]
public class GlobalAction_Wait : GlobalAction
{
    public float waitTime = 1.0f; // 待機時間

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // 指定された時間だけ待機する処理
        yield return new WaitForSeconds(waitTime);
    }
}
