using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundEffectData", menuName = "Sound/SoundEffectData", order = 1)]
public class SoundEffectData : ScriptableObject
{
    public AudioClip clip; // 効果音のクリップ
    public float volume = 1f; // 効果音の音量
    public float pitch = 1f; // 効果音のピッチ
}