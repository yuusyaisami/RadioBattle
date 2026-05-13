using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.InputSystem;

public class AdvanceUIButton : MonoBehaviour
{
    [Header("クリック対象とするImage")]
    public Image targetImage;
    public bool isUseSetting = false; // 設定マネージャーを使用するかどうか
    public RectTransform rectTransform;

    // イベントコールバック（ActionやUnityEventどちらでも）
    public event Action OnClick;
    public event Action OnRightClick; // 右クリックイベント
    public event Action<bool> OnPoint;
    public bool isInteractable = true; // ボタンが有効かどうか
    public bool isClickUp = false; // クリックアップイベントを使用するかどうか
    private void Start()
    {
        if (targetImage == null)
        {
            targetImage = GetComponent<Image>();
            if (targetImage == null)
            {
                Debug.LogError("AdvanceUIButton requires an Image component to function.");
            }
        }
        rectTransform = GetComponent<RectTransform>();
    }
    private bool isClick(int right)
    {
        if (!isInteractable) return false;
        if (isClickUp)
        {
            if (right == 1)
            {
                return InputManager.Instance.IsRightClickUp();
            }
            return InputManager.Instance.IsClickUp();
        }
        if (right == 1)
        {
            return InputManager.Instance.IsRightClickDown();
        }
        return InputManager.Instance.IsClickDown();
    }
    void Update()
    {
        // インタラクション対象のImageがnullなら無効
        if (targetImage == null || !targetImage.gameObject.activeInHierarchy)
            return;

        // セッティング画面が開いている場合は無効化
        if (!isUseSetting && SettingManager.Instance != null && SettingManager.Instance.isOpenSettingMenu)
        {
            return;
        }

        // マウスクリック（左ボタン）
        if (isClick(-1) && isInteractable)
        {
            if (IsPointerOverImage(targetImage))
            {
                OnClick?.Invoke();
            }
        }
        // マウスクリック（右ボタン）
        if (isClick(1) && isInteractable)
        {
            if (IsPointerOverImage(targetImage))
            {
                OnRightClick?.Invoke();
            }
        }
        // ポインターがImage上にあるかどうか
            bool isPointerOver = IsPointerOverImage(targetImage);
        if (OnPoint != null)
        {
            OnPoint?.Invoke(isPointerOver);
        }
        // ※スマホ対応ならInput.touchCountも判定追加
    }

    // RectTransform上にマウスカーソルが乗っているか判定
    bool IsPointerOverImage(Image img)
    {
        RectTransform rect = img.rectTransform;
        Vector2 localMousePosition;
        Vector2 pointerPosition = InputManager.Instance.GetPointerPosition();
        // スクリーン座標→ローカル座標
        bool isOver = RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect,
            pointerPosition,
            img.canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : img.canvas.worldCamera,
            out localMousePosition);

        if (!isOver)
            return false;

        // rect.sizeDeltaはアンカー設定によって変化するので注意
        return rect.rect.Contains(localMousePosition);
    }

    // 外部からクリックイベント追加
    public void AddClickListener(Action action)
    {
        OnClick += action;
    }
    public void AddRightClickListener(Action action)
    {
        OnRightClick += action;
    }

    public void RemoveClickListener(Action action)
    {
        OnClick -= action;
    }
    public void RemoveRightClickListener(Action action)
    {
        OnRightClick -= action;
    }
    public void RemoveAllListeners()
    {
        OnClick = null;
    }
}
