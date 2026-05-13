using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GameTitleViewer : MonoBehaviour
{
    public List<Image> MakiMakiTexts;
    public List<Image> RadioTalkTexts;

    public float textUp = 500f;
    public float textInterval = 0.2f;
    public float textDuration = 1f;

    public void Start()
    {
        foreach (Image text in MakiMakiTexts)
        {
            text.rectTransform.anchoredPosition += new Vector2(0, textUp);
        }
        foreach (Image text in RadioTalkTexts)
        {
            text.rectTransform.anchoredPosition += new Vector2(0, textUp);
        }
    }
    public void TitleGameStart()
    {
        StartCoroutine(ShowAnimationTitle());
    }
    private IEnumerator ShowAnimationTitle()
    {
        foreach (Image text in MakiMakiTexts)
        {
            text.rectTransform.DOAnchorPos3DY(text.rectTransform.anchoredPosition.y - textUp, textDuration);
            yield return new WaitForSeconds(textInterval);
        }
        foreach (Image text in RadioTalkTexts)
        {
            text.rectTransform.DOAnchorPos3DY(text.rectTransform.anchoredPosition.y - textUp, textDuration);
            yield return new WaitForSeconds(textInterval);
        }
    }
}
