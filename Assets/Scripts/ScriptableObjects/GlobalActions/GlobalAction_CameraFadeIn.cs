using System.Collections;
using UnityEngine;
[CreateAssetMenu(fileName = "CameraFadeIn", menuName = "GlobalActions/CameraFadeIn")]
public class GlobalAction_CameraFadeIn : GlobalAction
{
    public float duration;
    public override IEnumerator Execute(DialogueViewer dialogueViewer = null)
    {
        // Start the camera fade-in effect
        GlobalEventManager.Instance.TriggerOnCameraFadeIn(duration);
        yield return null;
    }
}
