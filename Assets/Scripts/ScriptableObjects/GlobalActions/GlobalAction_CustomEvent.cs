using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CustomEvent", menuName = "GlobalActions/CustomEvent")]
public class GlobalAction_CustomEvent : GlobalAction
{
    public string eventName; // イベント名

    public override IEnumerator Execute(DialogueViewer dialogPanel)
    {
        GlobalEventManager.Instance.TriggerOnCustomEvent(eventName);
        yield return null;
    }
}