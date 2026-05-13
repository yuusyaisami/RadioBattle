using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

// スプライトアニメーションのフレームを定義するクラス
[System.Serializable]
public class SpriteAnimationFrame
{
    public Sprite sprite; // このフレームで表示するスプライト
    public float duration; // このフレームの表示時間　(全体 + duration)の合計
    public int headWaitFrame; // このフレームの先頭待機フレーム数
    public List<string> triggerEvents;      // フレームでトリガーするイベントのリスト
}

public interface IAnimationEventReceiver
{
    void OnSpriteAnimationEvent(ImageAnimation sender, string eventName);
}

public class ImageAnimation : MonoBehaviour
{
    public List<AnimationData> animations = new(); // アニメーションデータのリスト
    public List<AnimationData> Animations => animations; // アニメーションデータのリストへのアクセサ
    private GlobalEventManager globalEvent; // globalEventの参照
    public List<string> log = new List<string>(); // ログ用のリスト
    private Coroutine currentAnimationCoroutine; // 現在のアニメーションコルーチン
    private readonly List<IAnimationEventReceiver> receivers = new List<IAnimationEventReceiver>();
    public string CurrentAnimationName;
    public AnimationData currentAnimationData; // 現在のアニメーションデータ
    private bool isForcePlay = false; // 止めることができない
    private int playVersion = 0; // アニメーションの再生バージョン管理
    // 登録関数
    public void RegisterReceiver(IAnimationEventReceiver receiver)
    {
        if (!receivers.Contains(receiver))
        {
            receivers.Add(receiver);
        }
    }

    // 解除関数
    public void UnregisterReceiver(IAnimationEventReceiver receiver)
    {
        receivers.Remove(receiver);
    }
    public void StopCurrentAnimation()
    {
        if (currentAnimationCoroutine != null)
        {
            StopCoroutine(currentAnimationCoroutine);
            currentAnimationCoroutine = null;
            CurrentAnimationName = null;
            isForcePlay = false;
        }
    }
    // SpriteAnimation.cs
    public virtual void Initialize()
    {
        globalEvent = GlobalEventManager.Instance;
        RegisterReceiver(globalEvent);
    }
    private void Awake()
    {
        Initialize();
    }
    public void SetAnimationData(AnimationData data)
    {
        if (data == null)
        {
            Debug.LogWarning("AnimationData is null. Cannot set animation data.");
            return;
        }
        // 新しいアニメーションデータを追加
        animations.Add(data);
    }
    public void RandomPlayAnimation(Action onComplete = null)
    {
        if (animations.Count == 0)
        {
            Debug.LogWarning("No animations available to play.");
            return;
        }
        // ランダムにアニメーションを選択
        int randomIndex = UnityEngine.Random.Range(0, animations.Count);
        string randomAnimationName = animations[randomIndex].animationName;
        PlayAnimation(randomAnimationName, onComplete);
    }

    public ImageAnimation PlayAnimation(string animationName, Action onComplete = null)
    {
        if (isForcePlay) return this;
        AnimationData animationData = animations.Find(anim => anim.animationName == animationName);
        if (animationData == null)
        {
            Debug.LogWarning($"Animation '{animationName}' not found.");
            return this;
        }

        // 1. キャンセルイベントは「止める前のアニメ」に対して必ず先に出す
        if (currentAnimationData != null && !string.IsNullOrEmpty(currentAnimationData.canceledEventName))
        {
            foreach (var receiver in receivers)
                receiver.OnSpriteAnimationEvent(this, currentAnimationData.canceledEventName);
        }

        // 2. 現在のアニメを止める
        StopCurrentAnimation();
        playVersion++;

        // 3. 新しいアニメを再生
        currentAnimationCoroutine = StartCoroutine(PlayAnimationCoroutine(animationData, onComplete, playVersion));
        CurrentAnimationName = animationName;
        log.Add($"{animationName}");
        return this;
    }
    public virtual void ClearAnimation()
    {
        if (currentAnimationCoroutine != null)
        {
            StopCoroutine(currentAnimationCoroutine);
            currentAnimationCoroutine = null;
            CurrentAnimationName = null;
            isForcePlay = false;
        }
        currentAnimationData = null;
    }

    public void PlayAnimationDirect(AnimationData animationData, Action onComplete = null, bool isForce = false)
    {
        isForcePlay = isForce;
        if (animationData == null)
        {
            Debug.LogWarning("AnimationData is null. Cannot play animation.");
            return;
        }
        

        if (currentAnimationData != null && !string.IsNullOrEmpty(currentAnimationData.canceledEventName))
        {
            foreach (var receiver in receivers)
                receiver.OnSpriteAnimationEvent(this, currentAnimationData.canceledEventName);
        }
        // ここを厳密に
        if (animationData.frames == null || animationData.frames.Length == 0 || animationData.frames[0] == null || animationData.frames[0].sprite == null)
        {
            Debug.LogWarning("[ImageAnimation] Invalid frames in AnimationData: " + animationData.animationName);
            return;
        }
        // 先頭フレームの健全性チェック
        var f0 = animationData.frames[0];
        if (f0 == null || f0.sprite == null)
            Debug.LogWarning($"[ImageAnimation] First frame invalid. frame is null? {f0==null}, sprite null? {f0?.sprite==null}");

        StopCurrentAnimation();
        playVersion++;
        currentAnimationCoroutine = StartCoroutine(PlayAnimationCoroutine(animationData, onComplete, playVersion));
        CurrentAnimationName = animationData.animationName;
        log.Add($"{animationData.animationName}");
    }

    private IEnumerator PlayAnimationCoroutine(AnimationData animationData, Action onComplete, int version)
    {
        try
        {
            currentAnimationData = animationData; // 現在のアニメーションデータを設定

            float frameTime = 1f / animationData.fps;

            bool didYield = false;
            while (true)
            {
                foreach (var frame in animationData.frames)
                {
                    if (version != playVersion) yield break;

                    int wait = frame.headWaitFrame;

                    // headWaitFrameが負なら「その絶対値分、次フレームを待つ“前”にイベントを先出し」
                    if (wait < 0)
                    {
                        // 1. 先にイベント＆Sprite
                        SetSpriteAndTrigger(frame);

                        // 2. 負の値分だけ待つ（過去に発火していたように見せる）
                        for (int h = 0; h < -wait; h++)
                        {
                            yield return null;
                            didYield = true;
                        }
                    }
                    else
                    {
                        // 1. 指定フレーム数だけ何もせず待つ
                        for (int h = 0; h < wait; h++)
                        {
                            yield return null;
                            didYield = true;
                        }

                        // 2. その後イベント＆Sprite
                        SetSpriteAndTrigger(frame);
                    }

                    // 3. 残りduration+frameTime分表示
                    float duration = frame.duration + frameTime;
                    float timer = 0f;
                    while (timer < duration)
                    {
                        if (version != playVersion) yield break;
                        timer += Time.deltaTime;
                        yield return null;
                        didYield = true;
                    }
                }
                if (!animationData.loop) break;
                // framesが0個の場合に強制yield
                if (!didYield)
                    yield return null;
            }
            if (!string.IsNullOrEmpty(animationData.endEventName))
            {
                foreach (var receiver in receivers)
                    receiver.OnSpriteAnimationEvent(this, animationData.endEventName);
            }
            onComplete?.Invoke();
        }
        finally
        {
            if (version == playVersion)
            {
                currentAnimationData = null; // アニメーションデータをクリア
                currentAnimationCoroutine = null;
                CurrentAnimationName = null;
                isForcePlay = false;
            }

        }
    }
    public void PlayFrameDirect(AnimationData animationData, int frameIndex)
    {
        // フレーム指定　(現在再生中のアニメーションを止める)
        StopCurrentAnimation();
        if (animationData != null && frameIndex >= 0 && frameIndex < animationData.frames.Length)
        {
            SetSpriteAndTrigger(animationData.frames[frameIndex]);
        }
    }
    // Spriteとイベントを同期で処理する関数
    public virtual void SetSpriteAndTrigger(SpriteAnimationFrame frame)
    {
        if (frame.triggerEvents != null && frame.triggerEvents.Count > 0)
        {
            foreach (var receiver in receivers)
            {
                foreach (var triggerEvent in frame.triggerEvents)
                {
                    if (string.IsNullOrEmpty(triggerEvent)) continue;
                    receiver.OnSpriteAnimationEvent(this, triggerEvent);
                }
            }
        }
    }
}
