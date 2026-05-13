using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


[RequireComponent(typeof(SpriteRenderer))]
public class SpriteAnimation : ImageAnimation
{
    private SpriteRenderer spriteRenderer; // スプライトレンダラー
    public SpriteRenderer GetSpriteRenderer()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        return spriteRenderer;
    }

    private void Awake()
    {
        Initialize();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Spriteとイベントを同期で処理する関数
    public override void SetSpriteAndTrigger(SpriteAnimationFrame frame)
    {
        spriteRenderer.sprite = frame.sprite;
        base.SetSpriteAndTrigger(frame);
    }
    public override void ClearAnimation()
    {
        StopCurrentAnimation();
        base.ClearAnimation();
        spriteRenderer.sprite = null;
    }

        
}
