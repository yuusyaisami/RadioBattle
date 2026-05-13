using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ZoomCamera", menuName = "GlobalActions/Camera/ZoomCamera", order = 4)]
public class GlobalAction_ZoomCamera : GlobalAction
{
    public float zoomFactor = 1.0f; // ズーム量
    public float duration = 1.0f; // ズームにかかる時間
    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // カメラのズーム処理
        GlobalEventManager.Instance.TriggerOnZoomCamera(zoomFactor, duration);

        yield return null;

    }
}
