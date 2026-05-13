using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// スプライトアニメーションのデータを定義するクラス
[CreateAssetMenu(fileName = "NewSpriteAnim", menuName = "Sprite Animation Data")]
public class AnimationData : ScriptableObject
{
    public string animationName; // アニメーションの名前
    public SpriteAnimationFrame[] frames;
    public float fps = 12f;
    public bool loop = true;
    public string canceledEventName = ""; // アニメーションキャンセル時に発火するイベント名
    public string endEventName = ""; // アニメーション終了時に発火するイベント名
    public float GetAnimationDuration()
    {
        // アニメーションのフレーム数とFPSからアニメーションの総時間を計算 (spriteAnimationFrameの特殊遅延時間も考慮)
        float totalDuration = 0f;
        foreach (var frame in frames)
        {
            totalDuration += frame.duration;
        }
        return totalDuration + (frames.Length / fps);
    }
}