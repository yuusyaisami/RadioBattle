using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "PlayBGM", menuName = "GlobalActions/Sound/PlayBGM", order = 1)]
public class GlobalAction_PlayBGM : GlobalAction
{
    public SoundEffectData bgmData;

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // BGMを再生する処理
        GlobalEventManager.Instance.TriggerOnPlayBackgroundMusic(bgmData);
        yield return null;
    }
}

        