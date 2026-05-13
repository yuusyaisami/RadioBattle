using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "StopBGM", menuName = "GlobalActions/Sound/StopBGM", order = 1)]
public class GlobalAction_StopBGM : GlobalAction
{
    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // BGMを停止する処理
        GlobalEventManager.Instance.TriggerOnStopBackgroundMusic();
        yield return null;
    }
}