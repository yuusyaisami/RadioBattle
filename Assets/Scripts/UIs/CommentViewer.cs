using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using System.Collections;

public class CommentViewer : MonoBehaviour
{
    public AdvanceText advanceTextPrefab;
    public RectTransform contentPanel;
    public float commentDuration = 5f;
    public float commentDelayInterval = 0.5f;
    public Rect commentStartRect = new Rect(1000, 0, 100, 400);
    private List<AdvanceText> activeComments = new List<AdvanceText>();
    public void StartComment(List<CommentData> commentDataList)
    {
        if (commentDataList == null || commentDataList.Count == 0)
        {
            Debug.LogWarning("No comments to display.");
            return;
        }
        int c = 0;
        foreach (var commentData in commentDataList)
        {
            AddComment(commentData, commentDelayInterval * c);
            c++;
        }
    }
    // コメントを追加   
    private void AddComment(CommentData commentData, float delay = 0f)
    {
        StartCoroutine(Easing.DelayAction(delay, () => StartCoroutine(ShowCommentCoroutine(commentData))));
    }

    private IEnumerator ShowCommentCoroutine(CommentData comment)
    {
        var advanceText = Instantiate(advanceTextPrefab, new Vector3(1000, 10000, 0), Quaternion.identity, contentPanel);
        advanceText.SetText(comment.commentText);
        advanceText.SetFontSizeFactor(comment.textSizeFactor);
        advanceText.SetColor(comment.textColor);
        yield return null; // 次のフレームでBounds取得（描画後）

        // 1. サイズ（Rect）取得
        Rect textBounds = advanceText.GetRenderedTextBounds();

        // 2. Y位置決定
        float availableY = FindAvailableY(textBounds.height);

        // 3. 配置（右端・Y確定）
        Vector3 start = new Vector3(commentStartRect.x, availableY, 0);
        advanceText.GetTextMeshPro().rectTransform.anchoredPosition = start;

        // 4. Tweenで左端まで流す
        Vector3 end = new Vector3(-commentStartRect.x - textBounds.width, availableY, 0);
        advanceText.GetTextMeshPro().rectTransform.DOAnchorPosX(end.x, commentDuration + comment.displayAddDuration)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                // 終了時にリストから除去、GameObject削除
                activeComments.Remove(advanceText);
                Destroy(advanceText.gameObject);
            });

        // リスト管理
        activeComments.Add(advanceText);
    }

    // Y位置を探索（重なり回避）
    float FindAvailableY(float height)
    {
        // Yレンジ（例：commentStartRect.yMin〜yMax）
        float minY = commentStartRect.y - commentStartRect.height / 2;
        float maxY = commentStartRect.y + commentStartRect.height / 2;
        const int tryMax = 32;

        for (int i = 0; i < tryMax; i++)
        {
            float candidateY = Random.Range(minY, maxY);
            Rect candidateRect = new Rect(commentStartRect.x, candidateY, commentStartRect.width, height);

            // 重なり判定
            bool overlap = false;
            foreach (var text in activeComments)
            {
                if (text.GetRenderedTextBounds().Overlaps(candidateRect))
                {
                    overlap = true;
                    break;
                }
            }
            if (!overlap)
                return candidateY;
        }
        // 空きがなければ適当
        return Random.Range(minY, maxY);
    }
}
