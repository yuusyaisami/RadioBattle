using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class TooltipTrigger : MonoBehaviour
{
    [TextArea]
    public string tipMessage;          // ツールチップに表示するテキスト
    public float waitTime = 0.6f;      // 何秒マウスを乗せたらTip表示

    private RectTransform rectTransform;
    private float hoverTimer = 0f;
    private bool isHovering = false;
    private bool tipActive = false;
    public bool isViewRight = true; // ツールチップを右側に表示するかどうか
    public bool isViewDown = false; // ツールチップを下側に表示するかどうか

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        Vector2 mousePosScreen = InputManager.Instance.PointerPositionInScreen;
        if (SettingManager.Instance.isOpenSettingMenu) return;
        // RectTransform領域上かどうか判定
        if (RectTransformUtility.RectangleContainsScreenPoint(rectTransform, mousePosScreen))
        {
            if (!isHovering)
            {
                isHovering = true;
                hoverTimer = 0f;
            }
            else
            {
                hoverTimer += Time.unscaledDeltaTime;
                if (!tipActive && hoverTimer >= waitTime)
                {
                    ShowTip(mousePosScreen);
                }
            }
        }
        else
        {
            if (isHovering || tipActive)
            {
                HideTip();
                isHovering = false;
                hoverTimer = 0f;
            }
        }
    }

    private void ShowTip(Vector2 mouseScreenPos)
    {
        TooltipManager.Instance.ShowTooltip(tipMessage, mouseScreenPos, isViewRight ? 1 : -1, isViewDown ? -1 : 1);
    }

    private void HideTip()
    {
        TooltipManager.Instance.HideTooltip();
    }
}
