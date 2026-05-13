using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TooltipManager : MonoBehaviour
{
    public static TooltipManager Instance;
    public RectTransform tooltipPanel; // Tipを表示するパネル
    public AdvanceText tooltipText; // Tipに使うText（AdvanceText派生必須）

    private void Awake()
    {
        Instance = this;
        HideTooltip();
    }

    public void ShowTooltip(string message, Vector2 position, int direction, int verticalDirection = 1)
    {
        tooltipPanel.gameObject.SetActive(true);
        tooltipText.SetText(message);
        tooltipPanel.position = position + tooltipText.GetRenderedTextBounds().size * new Vector2(direction, verticalDirection * 2);
    }
    public void HideTooltip()
    {
        tooltipPanel.gameObject.SetActive(false);
    }
}
