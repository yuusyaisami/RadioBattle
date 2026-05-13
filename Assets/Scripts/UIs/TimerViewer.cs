using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
public class TimerViewer : MonoBehaviour
{

    public float timerDuration = 60f; // タイマーの初期時間
    private float timer;
    private bool isRunning = false;
    private Coroutine timerCoroutine;
    public AdvanceText countdownText; // カウントダウンテキスト
    public Slider timerSlider; // タイマーのスライダー
    private RectTransform rectTransform;
    private Vector2 originalPosition;
    public Vector2 hidePosition = new Vector2(0, -100f); // 非表示位置
    public float attentionTime = 0.3f; // 注意時間
    private bool isAttentionActive = false;
    public List<Sprite> TimerSprites;
    public Image timerImage; // タイマーの画像
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalPosition = rectTransform.anchoredPosition;
        ResetTimer(); // 初期化
    }
    private void Start()
    {
        HideTimer(0f);
    }
    public void ShowTimer()
    {
        rectTransform.DOAnchorPosY(originalPosition.y, 0.5f); // 元の位置に戻す
        StartTimer(); // タイマーを開始
    }
    public void HideTimer(float delayDuration)
    {
        // Playerのボーナスを計算する
        float decisionFactor = Mathf.Lerp(1f, PlayerManager.Instance.decisionTimeFactor, (timer / timerDuration)); // 早いほどスコアにFactorがかかる
        ShowFactorScore(decisionFactor); // タイマーの残り時間を表示
        StopAttention();
        StopTimer();
        rectTransform.DOAnchorPosY(hidePosition.y, 0.5f).SetDelay(delayDuration);
    }

    private void StartTimer()
    {
        timer = timerDuration;
        isRunning = true;
        timerImage.sprite = TimerSprites[0]; // 最後のスプライトに設定
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
        }
        timerCoroutine = StartCoroutine(TimerRoutine());
    }
    private void StopTimer()
    {
        isRunning = false;
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
        }
    }

    private IEnumerator TimerRoutine()
    {
        while (isRunning && timer > 0)
        {
            timer -= Time.deltaTime;
            if (timerImage != null)
            {
                int index = Mathf.FloorToInt(timer / timerDuration * TimerSprites.Count);
                index = Mathf.Clamp(index, 0, TimerSprites.Count - 1); // 範囲外のインデックスを防ぐ
                timerImage.sprite = TimerSprites[index];
            }
            if (timer / timerDuration < attentionTime && !isAttentionActive)
            {
                StartAttention();
            }
            UpdateCountdown(); // カウントダウンテキストを更新
            yield return null;
        }
        isRunning = false;
        if (timer <= 0)
        {
            timer = 0;
            UpdateCountdown(); // 最後の更新
            OnTimerEnd();

        }
    }
    public (float currentTime, float startTime) GetRemainingTime()
    {
        return (timer, timerDuration);
    }
    public void ResetTimer()
    {
        timer = timerDuration;
        isRunning = false;
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }
    }
    private void OnTimerEnd()
    {
        // cardの選択が行われなかった場合、強制的にカードを選択させる
        UIManager.Instance.adjectiveCardPanel.RandomSelectCard();
        UIManager.Instance.themeCardPanel.RandomSelectCard();

        // 強制的に決定を行う
        UIManager.Instance.decisionButtonPanel.Decision();

        // アニメーションをキル
        StopAttention();
    }
    public void ShowFactorScore(float factor)
    {
        // タイマーをコピーする
        AdvanceText factorText = Instantiate(countdownText, transform);
        factorText.transform.SetParent(transform, true);
        factorText.SetText($"x{factor:F2}");
        factorText.transform.position = countdownText.transform.position;
        // 上に動かす
        factorText.GetTextMeshPro().rectTransform.DOAnchorPosY(factorText.GetTextMeshPro().rectTransform.anchoredPosition.y + 70f, 1f).OnComplete(()=>
        // フェードアウト
        factorText.GetTextMeshPro().DOFade(0f, 1.5f).SetEase(Ease.OutExpo).OnComplete(() =>
        {
            Destroy(factorText.gameObject);
        }));
    }
    public void UpdateCountdown()
    {
        if (countdownText != null)
        {
            countdownText.SetText($"{timer:F1}s");
        }
        if (timerSlider != null)
        {
            timerSlider.value = timer / timerDuration; // スライダーの値を更新
        }
    }
    public void StartAttention()
    {
        isAttentionActive = true;
        countdownText.GetTextMeshPro().DOColor(new Color(1f, 0.5f, 0.5f), attentionTime).SetLoops(-1, LoopType.Yoyo); // 注意を引くために色を変える
    }
    public void StopAttention()
    {
        isAttentionActive = false;
        countdownText.GetTextMeshPro().DOKill(); // 色のアニメーションを停止
        countdownText.GetTextMeshPro().color = Color.white; // 色を元に戻す
    }
}