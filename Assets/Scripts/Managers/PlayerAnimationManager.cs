using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerAnimationManager : MonoBehaviour
{
    public static PlayerAnimationManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public SpriteAnimation makiAnimation;
    public SpriteAnimation saeAnimation;

    private void Start()
    {
        // 初期化や設定が必要な場合はここに記述
        if (makiAnimation == null || saeAnimation == null)
        {
            Debug.LogError("Player animations are not set in PlayerAnimationManager.");
        }
        GlobalEventManager.Instance.OnCharacterAnimation += HandleCharacterAnimation;
        GlobalEventManager.Instance.OnCharacterAnimationAndOnCompleteAnimation += HandleCharacterAnimationAndOnCompleteEvent;
        GlobalEventManager.Instance.OnCharacterAnimationAndOnComplete += HandleCharacterAnimationAndOnCompleteEvent;
        GlobalEventManager.Instance.OnCustomEvent += HandleCustomEvent;
    }
    public void HandleCustomEvent(string eventName)
    {
        if (eventName == "GoTitle")
        {
            StartCoroutine(GoTitleScene());
        }
    }
    private IEnumerator GoTitleScene()
    {
        CameraManager.Instance.cameraEffects.SetCantFade(false); // フェードをキャンセルできるように設定
        CameraManager.Instance.cameraEffects.StartFadeCustom(1f, 1f);
        CameraManager.Instance.cameraEffects.SetCantFade(true); // 再度キャンセルできないように設定
        InputManager.isTutorial = false;
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadSceneAsync("TitleScene");
    }

    private void HandleCharacterAnimation(EntityType entityType, AnimationData animationData)
    {
        switch (entityType)
        {
            case EntityType.Maki:
                makiAnimation.PlayAnimationDirect(animationData);
                break;
            case EntityType.Sae:
                saeAnimation.PlayAnimationDirect(animationData);
                break;
            default:
                Debug.LogWarning("Unknown entity type: " + entityType);
                break;
        }
    }
    private void HandleCharacterAnimationAndOnCompleteEvent(EntityType entityType, AnimationData animationData, AnimationData onCompleteAnimationData)
    {
        switch (entityType)
        {
            case EntityType.Maki:
                makiAnimation.PlayAnimationDirect(animationData, () => saeAnimation.PlayAnimationDirect(onCompleteAnimationData));
                break;
            case EntityType.Sae:
                saeAnimation.PlayAnimationDirect(animationData, () => makiAnimation.PlayAnimationDirect(onCompleteAnimationData));
                break;
            default:
                Debug.LogWarning("Unknown entity type: " + entityType);
                break;
        }
    }
    private void HandleCharacterAnimationAndOnCompleteEvent(EntityType entityType, AnimationData animationData, System.Action onComplete)
    {
        switch (entityType)
        {
            case EntityType.Maki:
                makiAnimation.PlayAnimationDirect(animationData, onComplete);
                break;
            case EntityType.Sae:
                saeAnimation.PlayAnimationDirect(animationData, onComplete);
                break;
            default:
                Debug.LogWarning("Unknown entity type: " + entityType);
                break;
        }
    }
}
