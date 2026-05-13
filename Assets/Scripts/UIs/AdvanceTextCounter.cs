using System.Collections;
using UnityEngine;
using System.Text.RegularExpressions;

public class AdvanceTextCounter : AdvanceText
{
    public float countDuration = 1f;

    public void SetCount(float targetValue, string format = "0", bool plusSign = false)
    {
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        currentCoroutine = StartCoroutine(CountCoroutine(targetValue, format, plusSign));
    }
    public float GetCount()
    {
        // 元のテキストから数値を取得
        Match match = Regex.Match(textMeshPro.text, @"-?\d+(\.\d+)?");
        if (match.Success)
        {
            float.TryParse(match.Value, out float currentValue);
            return currentValue;
        }
        return 0f; // 数値が見つからない場合は0を返す
    }

    IEnumerator CountCoroutine(float targetValue, string format, bool plusSign)
    {
        // 元のテキストを保持
        string originalText = textMeshPro.text;

        // 数値マッチ（最初に出現した数値部分のみ）
        Match match = Regex.Match(textMeshPro.text, @"-?\d+(\.\d+)?");

        if (!match.Success)
        {
            //Debug.LogWarning("[AdvanceTextCounter] テキストに数値が含まれていません。");
            textMeshPro.text = "0"; // 数値を入れる
            match = Regex.Match(originalText, @"\d+(\.\d+)?");
        }

        float.TryParse(match.Value, out float currentValue);
        int valueIndex = match.Index;
        int valueLength = match.Length;

        float elapsed = 0f;

        while (elapsed < countDuration)
        {
            elapsed += Time.deltaTime;
            float t = Easing.EaseOutQuad(elapsed / countDuration);
            float interpolated = Mathf.Lerp(currentValue, targetValue, t);

            // 新しい数値に置き換えてテキストを生成
            string newValue = interpolated.ToString(format);
            string newText = originalText.Substring(0, valueIndex) + newValue + originalText.Substring(valueIndex + valueLength);

            // plusSignがtrueで、数値が0より大きい場合は+を付ける
            if (plusSign && interpolated > 0 && !newText.StartsWith("+"))
            {
                newText = "+" + newText;
            }
            // マイナスで+が付いている場合は削除
            else if (plusSign && interpolated < 0 && newText.StartsWith("+"))
            {
                newText = newText.Substring(1);
                int plusIndex = newText.IndexOf("+");
                if (plusIndex >= 0)
                {
                    newText = newText.Remove(plusIndex, 1);
                }
            }

            textMeshPro.text = newText;
            yield return null;
        }

        // 最終値にして終了
        string finalValue = targetValue.ToString(format);
        string finalText = originalText.Substring(0, valueIndex) + finalValue + originalText.Substring(valueIndex + valueLength);
        // もし数値の文字の前にプラス記号が必要なら追加
        if (plusSign && targetValue > 0 && !finalText.StartsWith("+"))
        {
            finalText = "+" + finalText;
        }
        // もしマイナスで前に+記号を付けた時があった場合　(finalTextに+が含まれている場合)
        else if (plusSign && targetValue <= 0 && finalText.StartsWith("+"))
        {
            // テキストmeshproから+を削除
            finalText = finalText.Substring(1);
            // まだplusが存在する場合、インデックスを指定して削除する
            int plusIndex = finalText.IndexOf("+");
            if (plusIndex >= 0)
            {
                finalText = finalText.Remove(plusIndex, 1);
            }

        }
        
        textMeshPro.text = finalText;
    }

}
