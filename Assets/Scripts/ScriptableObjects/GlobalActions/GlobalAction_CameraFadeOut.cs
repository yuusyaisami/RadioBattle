using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CameraFadeOut", menuName = "GlobalActions/CameraFadeOut")]
public class GlobalAction_CameraFadeOut : GlobalAction
{
    public float duration;
    public override IEnumerator Execute(DialogueViewer dialogueViewer = null)
    {
        // Start the camera fade-out effect
        GlobalEventManager.Instance.TriggerOnCameraFadeOut(duration);
        yield return null;
    }
}
