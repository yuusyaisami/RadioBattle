using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening; // DOTweenを使用するための名前空間
public class TurnAnnounceViewer : MonoBehaviour
{
    public AdvanceTextTypewriter announceText; // ターンアナウンステキスト
    public RectTransform rectTransform; // RectTransformコンポーネント
    public Vector2 originalPosition; // 元の位置
    public Vector2 middlePosition; // 中央位置
    public Vector2 targetPosition; // ターゲット位置（左端）

    private void Awake()
    {

    }

    private Coroutine currentMoveCoroutine;

    public void StartTurnAnnouncement(int turnNumber)
    {
        announceText.SetText($"Turn {turnNumber}"); // アナウンステキストを設定

        if (currentMoveCoroutine != null) StopCoroutine(currentMoveCoroutine);
        currentMoveCoroutine = StartCoroutine(Move());
    }
    public void EndTurnAnnouncement()
    {
        if (currentMoveCoroutine != null) StopCoroutine(currentMoveCoroutine);
        currentMoveCoroutine = null;
        rectTransform.DOKill(); // DOTweenアニメーションも停止
    }
    private IEnumerator Move()
    {

        // 右から中央へ
        rectTransform.anchoredPosition = originalPosition;
        bool isMoving = true;
        rectTransform.DOAnchorPos(middlePosition, 1.5f).SetEase(Ease.OutCubic).OnComplete(() =>
        {
            isMoving = false;
        });
        while (isMoving) yield return null;

        // 中央で少し待機（好みに合わせて調整、なければ0.3～0.5秒程度がおすすめ）
        yield return new WaitForSeconds(0.4f);

        // 中央から左端へ
        isMoving = true;
        rectTransform.DOAnchorPos(targetPosition, 1.5f).SetEase(Ease.InCubic).OnComplete(() =>
        {
            isMoving = false;
        });
        while (isMoving) yield return null;

        // アナウンスを非表示
        EndTurnAnnouncement();
    }
}
