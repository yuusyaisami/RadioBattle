using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlaySE", menuName = "GlobalActions/Sound/PlaySE", order = 1)]
public class GlobalAction_PlaySE : GlobalAction
{
    public SoundEffectData seData;

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // SEを再生する処理
        GlobalEventManager.Instance.TriggerOnPlaySoundEffect(seData);
        yield return null;
    }
}
