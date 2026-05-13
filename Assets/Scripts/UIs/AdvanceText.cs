using System.Collections;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class AdvanceText : MonoBehaviour
{
    protected TextMeshProUGUI textMeshPro;
    protected Coroutine currentCoroutine;
    private Coroutine _SmoothFontSize;
    public float fontSize;

    protected virtual void Awake()
    {
        textMeshPro = GetComponent<TextMeshProUGUI>();
        Init();

    }
    public virtual void Init()
    {
        if (textMeshPro == null)
        {
            textMeshPro = GetComponent<TextMeshProUGUI>();
            fontSize = textMeshPro.fontSize;
        }
        fontSize = textMeshPro.fontSize;
    }
    public void SetTextPosition(TextPositionType positionType)
    {
        if (textMeshPro == null) textMeshPro = GetComponent<TextMeshProUGUI>();
        if (textMeshPro == null) return;

        switch (positionType)
        {
            case TextPositionType.None:
                textMeshPro.alignment = TextAlignmentOptions.TopLeft;
                break;
            case TextPositionType.Center:
                textMeshPro.alignment = TextAlignmentOptions.Center;
                break;
        }
    }
     public void SetFontSize(float size)
    {
        if (textMeshPro == null) textMeshPro = GetComponent<TextMeshProUGUI>();
        if (textMeshPro == null) return;
        textMeshPro.fontSize = size;
        fontSize = size;
    }
    public void SetFontSizeFactor(float factor)
    {
        if (textMeshPro == null) textMeshPro = GetComponent<TextMeshProUGUI>();
        if (textMeshPro == null) return;
        textMeshPro.fontSize = fontSize * factor;
    }
    public void SetFontSizeFactorSmooth(float targetFactor, float duration)
    {
        if (textMeshPro == null) textMeshPro = GetComponent<TextMeshProUGUI>();
        if (textMeshPro == null) return;

        if (_SmoothFontSize != null) StopCoroutine(_SmoothFontSize);
        _SmoothFontSize = StartCoroutine(SmoothFontSizeFactorCoroutine(targetFactor, duration));
    }
    private IEnumerator SmoothFontSizeFactorCoroutine(float targetFactor, float duration)
    {
        float startFactor = fontSize / textMeshPro.fontSize;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            SetFontSizeFactor(Mathf.Lerp(startFactor, targetFactor, t));
            yield return null;
        }
        SetFontSizeFactor(targetFactor);
    }
    // テキストの複製を作成する（演出用）
    public TextMeshProUGUI CreateCopy()
    {
        var copyObj = Instantiate(textMeshPro, transform.parent);
        copyObj.transform.position = textMeshPro.transform.position;
        copyObj.text = textMeshPro.text;
        copyObj.gameObject.SetActive(true);
        return copyObj;
    }
    public TextMeshProUGUI GetTextMeshPro()
    {
        return textMeshPro;
    }
    public float GetAlpha()
    {
        return textMeshPro.alpha;
    }
    public void SetAlpha(float alpha)
    {
        textMeshPro.alpha = alpha;
    }
    public Rect GetRenderedTextBounds()
    {
        textMeshPro.ForceMeshUpdate(); // 必須

        var textInfo = textMeshPro.textInfo;
        if (textInfo.characterCount == 0)
            return new Rect(0, 0, 0, 0);

        float minX = float.MaxValue;
        float minY = float.MaxValue;
        float maxX = float.MinValue;
        float maxY = float.MinValue;

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            var charInfo = textInfo.characterInfo[i];
            if (!charInfo.isVisible) continue;

            // 文字の4頂点を取得
            Vector3 bl = charInfo.bottomLeft;
            Vector3 tr = charInfo.topRight;

            minX = Mathf.Min(minX, bl.x);
            minY = Mathf.Min(minY, bl.y);
            maxX = Mathf.Max(maxX, tr.x);
            maxY = Mathf.Max(maxY, tr.y);
        }

        // ローカル座標系でのRect（ワールド座標で欲しいなら変換）
        return new Rect(minX, minY, maxX - minX, maxY - minY);
    }
    
    // 移動＆フェードアウトアニメーション（演出用）
    public IEnumerator MoveAndFadeOut(TextMeshProUGUI text, Vector3 startPos, Vector3 endPos, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float ease = Easing.EaseOutBack(t);
            text.transform.position = Vector3.LerpUnclamped(startPos, endPos, ease);
            text.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }
        Destroy(text.gameObject);
    }

    // 通常描画
    public virtual void SetText(string text)
    {
        textMeshPro.text = text;
    }
    
    public virtual void Fade(float fromAlpha, float toAlpha, float duration)
    {
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        currentCoroutine = StartCoroutine(FadeCoroutine(fromAlpha, toAlpha, duration));
    }
    public void SetColor(Color color)
    {
        if (textMeshPro == null) textMeshPro = GetComponent<TextMeshProUGUI>();
        if (textMeshPro != null)
        {
            textMeshPro.color = color;
        }
        else
        {
            Debug.LogWarning("TextMeshProUGUI component is not found.");
        }
    }

    protected IEnumerator FadeCoroutine(float fromAlpha, float toAlpha, float duration)
    {
        float elapsed = 0f;
        Color originalColor = textMeshPro.color;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(fromAlpha, toAlpha, elapsed / duration);
            textMeshPro.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }
        textMeshPro.color = new Color(originalColor.r, originalColor.g, originalColor.b, toAlpha);
    }
    // 特定の文字の色を変える（インデックス指定）
    public void SetColorAtIndex(int index, Color color)
    {
        textMeshPro.ForceMeshUpdate();
        var textInfo = textMeshPro.textInfo;
        if (index < 0 || index >= textInfo.characterCount) return;

        var charInfo = textInfo.characterInfo[index];
        if (!charInfo.isVisible) return;

        int matIndex = charInfo.materialReferenceIndex;
        int vertIndex = charInfo.vertexIndex;
        Color32[] colors = textInfo.meshInfo[matIndex].colors32;

        for (int i = 0; i < 4; i++)
            colors[vertIndex + i] = color;

        textMeshPro.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
    }

    // 特定の文字またはインデックスの座標変更（オフセット）
    public void SetPositionOffsetAtIndex(int index, Vector3 offset)
    {
        textMeshPro.ForceMeshUpdate();
        var textInfo = textMeshPro.textInfo;
        if (index < 0 || index >= textInfo.characterCount) return;

        var charInfo = textInfo.characterInfo[index];
        if (!charInfo.isVisible) return;

        int matIndex = charInfo.materialReferenceIndex;
        int vertIndex = charInfo.vertexIndex;
        Vector3[] vertices = textInfo.meshInfo[matIndex].vertices;

        for (int i = 0; i < 4; i++)
            vertices[vertIndex + i] += offset;

        textMeshPro.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
    }

    // 特定の文字（char）すべての色変更
    public void SetColorForChar(char target, Color color)
    {
        textMeshPro.ForceMeshUpdate();
        var textInfo = textMeshPro.textInfo;
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            if (textInfo.characterInfo[i].character == target)
                SetColorAtIndex(i, color);
        }
    }

    // 特定の文字（char）すべての座標オフセット
    public void SetPositionOffsetForChar(char target, Vector3 offset)
    {
        textMeshPro.ForceMeshUpdate();
        var textInfo = textMeshPro.textInfo;
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            if (textInfo.characterInfo[i].character == target)
                SetPositionOffsetAtIndex(i, offset);
        }
    }
    
}
