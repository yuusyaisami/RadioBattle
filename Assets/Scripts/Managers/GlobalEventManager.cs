using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class GlobalEventManager : MonoBehaviour, IAnimationEventReceiver
{
    public static GlobalEventManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public event System.Action<CardData, CardData> OnDecision;
    public event System.Action OnEndTurn; // ターン終了イベント
    public void TriggerOnEndTurn()
    {
        OnEndTurn?.Invoke();
    }

    // GameEndゲームの終了をトリガーするイベント
    public event System.Action OnGameEnd;
    public void TriggerOnGameEnd() => OnGameEnd?.Invoke();

    public event System.Action<string> OnCustomEvent;
    public void TriggerOnCustomEvent(string eventName) => OnCustomEvent?.Invoke(eventName);

    public event System.Action<float, float> OnCameraStartVerticalOscillation; // 垂直方向の揺れイベント
    public void TriggerOnCameraStartVerticalOscillation(float duration, float magnitude) => OnCameraStartVerticalOscillation?.Invoke(duration, magnitude);
    public event System.Action OnCameraEndVerticalOscillation; // 水平方向の揺れイベント
    public void TriggerOnCameraEndVerticalOscillation() => OnCameraEndVerticalOscillation?.Invoke();
    public event System.Action<float, float> OnShakeCamera; // カメラの揺れイベント
    public void TriggerOnShakeCamera(float duration, float magnitude) => OnShakeCamera?.Invoke(duration, magnitude);

    public event System.Action<EntityType, float, Vector3> OnCameraMoveToCharacter;
    public void TriggerOnCameraMoveToCharacter(EntityType entityType, float speed, Vector3 offset = default(Vector3)) => OnCameraMoveToCharacter?.Invoke(entityType, speed, offset);

    // カメラの暗転
    public event System.Action<float> OnCameraFadeOut; // カメラのフェードアウトイベント
    public void TriggerOnCameraFadeOut(float duration) => OnCameraFadeOut?.Invoke(duration);
    public event System.Action<float> OnCameraFadeIn; // カメラのフェードインイベント
    public void TriggerOnCameraFadeIn(float duration) => OnCameraFadeIn?.Invoke(duration);

    public event System.Action<float, float> OnShakeLight; // ライトの揺れイベント
    public void TriggerOnShakeLight(float duration, float magnitude) => OnShakeLight?.Invoke(duration, magnitude);

    public event System.Action<float, float> OnShakeScreen; // 画面の揺れイベント
    public void TriggerOnShakeScreen(float duration, float magnitude) => OnShakeScreen?.Invoke(duration, magnitude);

    public event System.Action<float, float> OnZoomCamera; // カメラのズームイベント
    public void TriggerOnZoomCamera(float zoom, float duration) => OnZoomCamera?.Invoke(zoom, duration);

    public event System.Action<float, float> OnDeltaLight; // ライトの変化イベント
    public void TriggerOnDeltaLight(float duration, float magnitude) => OnDeltaLight?.Invoke(duration, magnitude);

    public event System.Action<float, float> OnGlobalLightDelta; // グローバルライトの変化イベント
    public void TriggerOnGlobalLightDelta(float duration, float magnitude) => OnGlobalLightDelta?.Invoke(duration, magnitude);

    // themeテキスト
    public event System.Action<string> OnThemeText; // テーマテキストイベント
    public void TriggerOnThemeText(string themeText) => OnThemeText?.Invoke(themeText);

    // Souond
    public event System.Action<SoundEffectData> OnPlaySoundEffect; // 効果音再生イベント
    public void TriggerOnPlaySoundEffect(SoundEffectData soundData) => OnPlaySoundEffect?.Invoke(soundData);
    public event System.Action<SoundEffectData> OnPlayBackgroundMusic; // 背景音楽再生イベント
    public void TriggerOnPlayBackgroundMusic(SoundEffectData soundData) => OnPlayBackgroundMusic?.Invoke(soundData);
    public event System.Action OnStopBackgroundMusic; // 背景音楽停止イベント
    public void TriggerOnStopBackgroundMusic() => OnStopBackgroundMusic?.Invoke();
    public event System.Action OnRePlayBackgroundMusic; // 背景音楽再生イベント
    public void TriggerOnRePlayBackgroundMusic() => OnRePlayBackgroundMusic?.Invoke();
    public event System.Action OnPauseBackgroundMusic; // 背景音楽一時停止イベント
    public void TriggerOnPauseBackgroundMusic() => OnPauseBackgroundMusic?.Invoke();
    public event System.Action OnResumeBackgroundMusic; // 背景音楽再開イベント
    public void TriggerOnResumeBackgroundMusic() => OnResumeBackgroundMusic?.Invoke();

    public event System.Action<EntityType> OnTalkVoice; // セリフの音声イベント
    public void TriggerOnTalkVoice(EntityType entityType) => OnTalkVoice?.Invoke(entityType);

    // キャラクターのアニメーション系
    public event System.Action<EntityType, AnimationData> OnCharacterAnimation;
    public void TriggerOnCharacterAnimation(EntityType entityType, AnimationData animationData) => OnCharacterAnimation?.Invoke(entityType, animationData);

    public event System.Action<EntityType, AnimationData, AnimationData> OnCharacterAnimationAndOnCompleteAnimation;
    public void TriggerOnCharacterAnimationAndOnCompleteAnimation(EntityType entityType, AnimationData animationData, AnimationData onCompleteAnimationData) => OnCharacterAnimationAndOnCompleteAnimation?.Invoke(entityType, animationData, onCompleteAnimationData);
    public event System.Action<EntityType, AnimationData, System.Action> OnCharacterAnimationAndOnComplete;
    public void TriggerOnCharacterAnimationAndOnComplete(EntityType entityType, AnimationData animationData, System.Action onCompleteAction) => OnCharacterAnimationAndOnComplete?.Invoke(entityType, animationData, onCompleteAction);

    // 決定ボタンが押されたときのイベント (UnityのUIボタンから呼び出される)
    public void TriggerDecision(CardData adjectiveCardData, CardData themeCardData)
    {
        OnDecision?.Invoke(adjectiveCardData, themeCardData);
    }
    public void OnSpriteAnimationEvent(ImageAnimation sender, string eventName)
    {
        // イベント処理の実装

    }


    // SetCard時のイベント
    public event System.Action<CardData, CardData, bool> OnSetCard;
    public void TriggerOnSetCard(CardData oldCardData, CardData newCardData, bool isAddAnimation) => OnSetCard?.Invoke(oldCardData, newCardData, isAddAnimation);
}
