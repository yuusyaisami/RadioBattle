using UnityEngine;

public class UIAnimation : ImageAnimation
{
    private UnityEngine.UI.Image uiImage; // UI用のImageコンポーネント
    public UnityEngine.UI.Image GetUIImage()
    {
        if (uiImage == null)
        {
            uiImage = GetComponent<UnityEngine.UI.Image>();
        }
        return uiImage;
    }
    private void Start()
    {
        Initialize();
        uiImage = GetComponent<UnityEngine.UI.Image>();
        if (uiImage.sprite == null)
        {
            uiImage.sprite = UIManager.Instance.defaultImage; // デフォルトの画像を設定
        }
    }
    // Spriteとイベントを同期で処理する関数
    public override void SetSpriteAndTrigger(SpriteAnimationFrame frame)
    {
        if (frame == null)
        {
            Debug.LogError("[UIAnimation] frame is null");
            return;
        }
        if (frame.sprite == null)
        {
            Debug.LogError($"[UIAnimation] frame.sprite is null (frame index/name: {frame})");
            return;
        }
        if (uiImage == null)
        {
            uiImage = GetComponent<UnityEngine.UI.Image>();
        }
        if (uiImage == null)
        {
            Debug.LogError("[UIAnimation] uiImage is null");
            return;
        }
        uiImage.sprite = frame.sprite;
        base.SetSpriteAndTrigger(frame);
    }
    public override void ClearAnimation()
    {
        StopCurrentAnimation();
        base.ClearAnimation();
        uiImage.sprite = UIManager.Instance.defaultImage;
    }
}
