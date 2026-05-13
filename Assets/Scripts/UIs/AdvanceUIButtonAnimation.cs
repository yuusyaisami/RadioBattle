using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using DG.Tweening;
public class AdvanceUIButtonAnimation : MonoBehaviour
{
    public AdvanceUIButton button; // 対象のボタン
    private UIAnimation uiAnimation; // UIアニメーションコンポーネント
    public GameObject targetImage;
    private Image targetImageComponent; // 対象のImageコンポーネント
    private MaterialController materialController;
    public float baseFlash = 0f; // 基本のフラッシュ強度
    public float onMouseFlash = -0.5f; // マウスオーバー時のフラッシュ強度
    public float onClickFlash = 0.8f; // クリック時のフラッシュ強度
    public float flashDuration = 0.2f; // フラッシュの持続時間

    public AnimationData normalAnimation; // 通常時のアニメーションデータ
    public AnimationData hoverAnimation; // ホバー時のアニメーションデータ
    public AnimationData clickAnimation; // クリック時のアニメーションデータ
    private void Start()
    {
        if (button == null)
        {
            button = GetComponent<AdvanceUIButton>();
        }
        if (targetImage == null)
        {
            Debug.LogError("Target Image is not assigned in AdvanceUIButtonAnimation.");
        }
        else
        {
            targetImageComponent = targetImage.GetComponent<Image>();
            materialController = targetImage.GetComponent<MaterialController>();
            if (materialController == null)
            {
                materialController = targetImage.AddComponent<MaterialController>();
            }
        }
        button.OnClick += OnButtonClicked; // ボタンのクリックイベントにリスナーを追加
        button.OnPoint += OnButtonPointer; // ポインターイベントにリスナーを追加
        uiAnimation = GetComponent<UIAnimation>();
        if (uiAnimation == null)
        {
            uiAnimation = gameObject.AddComponent<UIAnimation>();
        }
    }
    public void StartFade(float targetAlpha, float duration)
    {
        if (targetImageComponent != null)
        {
            targetImageComponent.DOFade(targetAlpha, duration).SetEase(Ease.InOutQuad);
        }
        else
        {
            Debug.LogError("Target Image component is not assigned or missing.");
        }
    }

    private void OnButtonClicked()
    {
        // ボタンがクリックされたときの処理
        if (materialController != null)
        {
            materialController.StartFlash(onClickFlash + baseFlash, flashDuration);
        }
        if (uiAnimation != null && clickAnimation != null)
        {
            if (uiAnimation.currentAnimationData != clickAnimation)
            {
                uiAnimation.PlayAnimationDirect(clickAnimation);
            }
        }
    }
    private void OnButtonPointer(bool isPointerOver)
    {
        // ポインターがボタン上にあるかどうかの処理
        if (isPointerOver)
        {
            // ポインターがボタン上にある場合の処理
            if (materialController != null)
            {
                materialController.SetFlash(onMouseFlash + baseFlash);
            }
            if (hoverAnimation != null && uiAnimation.currentAnimationData != hoverAnimation && (clickAnimation == null || uiAnimation.currentAnimationData != clickAnimation))
            {
                uiAnimation.PlayAnimationDirect(hoverAnimation);
            }
        }
        else
        {
            // ポインターがボタン上にない場合の処理
            if (materialController != null)
            {
                materialController.SetFlash(baseFlash); // フラッシュをリセット
            }

            if (normalAnimation != null && uiAnimation.currentAnimationData != normalAnimation && (clickAnimation == null || uiAnimation.currentAnimationData != clickAnimation))
            {
                uiAnimation.PlayAnimationDirect(normalAnimation);
            }
        }
    }
}
