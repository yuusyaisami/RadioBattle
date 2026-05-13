using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "CameraStartVerticalOscillation", menuName = "GlobalActions/Camera/CameraStartVerticalOscillation", order = 1)]
public class GlobalAction_CameraStartVerticalOscillation : GlobalAction
{
    public float oscillationAmplitude = 0.5f; // 振動の振幅
    public float oscillationFrequency = 1.0f; // 振動の周波数
    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // カメラの垂直振動を開始させる処理
        GlobalEventManager.Instance.TriggerOnCameraStartVerticalOscillation(oscillationAmplitude, oscillationFrequency);
        yield return null;
    }
}
