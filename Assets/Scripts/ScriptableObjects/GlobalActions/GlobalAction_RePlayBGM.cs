using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "RePlayBGM", menuName = "GlobalActions/Sound/RePlayBGM", order = 1)]
public class GlobalAction_RePlayBGM : GlobalAction
{

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // BGMを再生する処理
        GlobalEventManager.Instance.TriggerOnRePlayBackgroundMusic();
        yield return null;
    }
}
