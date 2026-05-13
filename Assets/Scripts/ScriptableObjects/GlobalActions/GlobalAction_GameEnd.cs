using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "GameEnd", menuName = "GlobalActions/GameEnd")]
public class GlobalAction_GameEnd : GlobalAction
{
    public override IEnumerator Execute(DialogueViewer dialogueViewer = null)
    {
        // Trigger the game end event
        GlobalEventManager.Instance.TriggerOnGameEnd();
        yield return null;
    }
}
