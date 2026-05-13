using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
[System.Serializable]
public class PlayerStatusEffectData
{
    public AdvanceTextCounter counter; // カウンター
    public AdvanceTextCounter deltaCounter; // テキストタイプライター
    public AdvanceTextCounter deltaWeight;
    private Vector2 originalDeltaWeight;
    public Vector2 diffEffectPosition = new Vector2(0, 0); // status更新の演出のための位置
    public float duration = 0.5f;
    public float fontSizeFactor = 1f; // フォントサイズの倍率
    public int order = 0; // 表示順序
    public float currentValue = 0f; // 現在の値
    public float diffValue = 0f; // 差分の値
    Tween deltaTween; // 差分のアニメーション用のTween
    public void Init()
    {
        if(deltaWeight != null)
            originalDeltaWeight = deltaWeight.GetTextMeshPro().rectTransform.anchoredPosition;

    }
    public void ReturnWeight()
    {
        deltaWeight.GetTextMeshPro().rectTransform.anchoredPosition = originalDeltaWeight;
        deltaWeight.GetTextMeshPro().DOFade(0.5f, 0.5f);
    }
    public float GetCount()
    {
        return counter.GetCount();
    }
    public void SetValueCount(float value)
    {
        counter.SetCount(value);
    }
    public void SetDeltaValueCount(float value)
    {
        if (value == 0f)
        {
            if (deltaTween != null && deltaTween.IsActive())
                deltaTween.Kill();
            deltaTween = deltaCounter.GetTextMeshPro().DOFade(0f, 0.25f);
        }
        else
        {
            if (deltaTween != null && deltaTween.IsActive())
                deltaTween.Kill();
            deltaTween = deltaCounter.GetTextMeshPro().DOFade(0.7f, 0.25f);
            deltaCounter.SetCount(value, plusSign: true);
        }
    }

}
public class PlayerStatusViewer : MonoBehaviour
{
    public class StatusStructureData
    {
        public float mental = 0f; // mentalの値
        public float charisma = 0f; // charismaの値
        public float intell = 0f; // intellの値
        public float viewer = 0f; // viewerの値
        public float reputation = 0f; // reputationの値
        public float attention = 0f; // attentionの値
        public float novelty = 0f; // noveltyの値
        public StatusStructureData(float mental, float charisma, float intell, float viewer, float reputation, float attention, float novelty)
        {
            this.mental = mental;
            this.charisma = charisma;
            this.intell = intell;
            this.viewer = viewer;
            this.reputation = reputation;
            this.attention = attention;
            this.novelty = novelty;
        }
    }
    public AdvanceTextCounter viewerText1;
    private Vector2 originalViewerText1Position;
    public AdvanceTextCounter viewerText2;
    private Vector2 originalViewerText2Position;
    public AdvanceTextTypewriter noveltyText;
    public AdvanceTextTypewriter baseViewerText;

    public AdvanceText currentTurnText;
    public AdvanceTextCounter bonusText;
    public UIAnimation bonusAnimation;
    private Vector2 bonusAnimationOriginalPosition;
    private Vector2 bonusTextOriginalPosition;
    public AnimationData bonusDO;
    public PlayerStatusEffectData mentalCounter;
    public PlayerStatusEffectData charismaCounter;
    public PlayerStatusEffectData intellCounter;
    public PlayerStatusEffectData viewerCounter;
    public PlayerStatusEffectData reputationCounter;
    public PlayerStatusEffectData attentionCounter;
    public PlayerStatusEffectData noveltyCounter;
    private Coroutine weightAnimationCoroutine;
    private List<Tween> weightTweens = new List<Tween>(); // ウェイトアニメーション用のTweenリスト

    public AdvanceTextTypewriter themeText; // テーマテキスト
    public float DiffCounterDuration = 0.5f; // ステータスの差分カウンターの演出時間
    public float orderWaitTime = 0.2f;
    private void Start()
    {
        GlobalEventManager.Instance.OnThemeText += SetThemeText;
        GlobalEventManager.Instance.OnSetCard += UpdateDeltaStatus;

        mentalCounter.Init(); charismaCounter.Init(); intellCounter.Init();
        viewerCounter.Init(); reputationCounter.Init(); attentionCounter.Init(); noveltyCounter.Init();

        originalViewerText1Position = viewerText1.GetTextMeshPro().rectTransform.anchoredPosition;
        originalViewerText2Position = viewerText2.GetTextMeshPro().rectTransform.anchoredPosition;

        var LDS = PlayerManager.Instance.CalDeltaViewer(PlayerManager.Instance.playerStatusData);
        noveltyText.SetText($"{Mathf.Max(0f, LDS.noveltyMultiplier - 0.5f):F1} ~ {LDS.noveltyMultiplier + 0.5f:F1}");
        baseViewerText.SetText($"{LDS.baseViewers:F0}"); // ベースビューアーの値を設定
        reputationCounter.deltaWeight.SetCount(LDS.reputationMultiplier, "0.0");
        reputationCounter.deltaWeight.GetTextMeshPro().DOFade(0.5f, 0.5f);
        attentionCounter.deltaWeight.SetCount(LDS.attentionMultiplier, "0.0");
        attentionCounter.deltaWeight.GetTextMeshPro().DOFade(0.5f, 0.5f);

        bonusAnimationOriginalPosition = bonusAnimation.GetComponent<RectTransform>().anchoredPosition;
        bonusAnimation.GetComponent<Image>().DOFade(0f, 0.1f);
        bonusTextOriginalPosition = bonusText.GetTextMeshPro().rectTransform.anchoredPosition;
    }
    private void SetThemeText(string theme)
    {
        if (themeText != null)
        {
            themeText.SetText(theme); // テーマテキストを設定
        }

    }
    private void ResetDeltaCounter()
    {
        mentalCounter.SetDeltaValueCount(0);
        charismaCounter.SetDeltaValueCount(0);
        intellCounter.SetDeltaValueCount(0);
        viewerCounter.SetDeltaValueCount(0);
        reputationCounter.SetDeltaValueCount(0);
        attentionCounter.SetDeltaValueCount(0);
        noveltyCounter.SetDeltaValueCount(0);
    }
    // addAnimationで合算アニメーションを行う
    public void UpdateDeltaStatus(CardData adjective, CardData theme, bool isAddAnimation = false)
    {
        // 札がセットされたときに実行する
        if (isAddAnimation)
        {
            // アニメーションを追加する
        }
        if (adjective == null && theme == null)
        {
            // すべてリセットする
            ResetDeltaCounter();
        }
        else
        {
            StatusEffectData adjectiveEffect = adjective?.statusEffectData;
            StatusEffectData themeEffect = theme?.statusEffectData;
            StatusData statusData = PlayerManager.Instance.CalDeltaStatus(adjectiveEffect, themeEffect);
            Debug.Log($"UpdateDeltaStatus: Mental={statusData.GetPlayerStatus(PlayerStatusType.Mental)?.value}, Charisma={statusData.GetPlayerStatus(PlayerStatusType.Charismatic)?.value}, Intell={statusData.GetPlayerStatus(PlayerStatusType.Intellectual)?.value}, Viewer={statusData.GetRadioStatus(RadioStatusType.Viewers)?.value}, Reputation={statusData.GetRadioStatus(RadioStatusType.Reputation)?.value}, Attention={statusData.GetRadioStatus(RadioStatusType.Attention)?.value}, Novelty={statusData.GetRadioStatus(RadioStatusType.Novelty)?.value}");
            float mentalDiff = statusData.GetPlayerStatus(PlayerStatusType.Mental)?.value ?? 0f;
            mentalCounter.SetDeltaValueCount(mentalDiff);
            float charismaDiff = statusData.GetPlayerStatus(PlayerStatusType.Charismatic)?.value ?? 0f;
            charismaCounter.SetDeltaValueCount(charismaDiff);
            float intellDiff = statusData.GetPlayerStatus(PlayerStatusType.Intellectual)?.value ?? 0f;
            intellCounter.SetDeltaValueCount(intellDiff);

            // 下記ラジオステータスは、weightも考慮して差分を計算する
            float reputationDiff = statusData.GetRadioStatus(RadioStatusType.Reputation)?.value ?? 0f;
            reputationCounter.SetDeltaValueCount(reputationDiff);
            float attentionDiff = statusData.GetRadioStatus(RadioStatusType.Attention)?.value ?? 0f;
            attentionCounter.SetDeltaValueCount(attentionDiff);
            float noveltyDiff = statusData.GetRadioStatus(RadioStatusType.Novelty)?.value ?? 0f;
            noveltyCounter.SetDeltaValueCount(noveltyDiff);
        }
    }
    public void UpdateViewerStatus(bool isAnimation = true)
    {
        currentTurnText.SetText($"{AllGameManager.Instance.currentTurnCount} / {AllGameManager.Instance.maxTurnCount + 1}");
        // ステータスの更新
        PlayerManager playerManager = PlayerManager.Instance;
        StatusData statusData = playerManager.playerStatusData;

        // statusの差分を取得
        float mentalDiff = Mathf.Abs(statusData.GetPlayerStatus(PlayerStatusType.Mental).value - mentalCounter.GetCount()) < 0.01f ? 0f : statusData.GetPlayerStatus(PlayerStatusType.Mental).value - mentalCounter.GetCount();
        float charismaDiff = Mathf.Abs(statusData.GetPlayerStatus(PlayerStatusType.Charismatic).value - charismaCounter.GetCount()) < 0.01f ? 0f : statusData.GetPlayerStatus(PlayerStatusType.Charismatic).value - charismaCounter.GetCount();
        float intellDiff = Mathf.Abs(statusData.GetPlayerStatus(PlayerStatusType.Intellectual).value - intellCounter.GetCount()) < 0.01f ? 0f : statusData.GetPlayerStatus(PlayerStatusType.Intellectual).value - intellCounter.GetCount();
        float viewerDiff = Mathf.Abs(statusData.GetRadioStatus(RadioStatusType.Viewers).value - viewerCounter.GetCount()) < 0.01f ? 0f : statusData.GetRadioStatus(RadioStatusType.Viewers).value - viewerCounter.GetCount();
        float reputationDiff = Mathf.Abs(statusData.GetRadioStatus(RadioStatusType.Reputation).value - reputationCounter.GetCount()) < 0.01f ? 0f : statusData.GetRadioStatus(RadioStatusType.Reputation).value - reputationCounter.GetCount();
        float attentionDiff = Mathf.Abs(statusData.GetRadioStatus(RadioStatusType.Attention).value - attentionCounter.GetCount()) < 0.01f ? 0f : statusData.GetRadioStatus(RadioStatusType.Attention).value - attentionCounter.GetCount();
        float noveltyDiff = Mathf.Abs(statusData.GetRadioStatus(RadioStatusType.Novelty).value - noveltyCounter.GetCount()) < 0.01f ? 0f : statusData.GetRadioStatus(RadioStatusType.Novelty).value - noveltyCounter.GetCount();

        // 内部数値を先に更新する
        mentalCounter.currentValue = statusData.GetPlayerStatus(PlayerStatusType.Mental).value;
        charismaCounter.currentValue = statusData.GetPlayerStatus(PlayerStatusType.Charismatic).value;
        intellCounter.currentValue = statusData.GetPlayerStatus(PlayerStatusType.Intellectual).value;
        viewerCounter.currentValue = statusData.GetRadioStatus(RadioStatusType.Viewers).value;
        reputationCounter.currentValue = statusData.GetRadioStatus(RadioStatusType.Reputation).value;
        attentionCounter.currentValue = statusData.GetRadioStatus(RadioStatusType.Attention).value;
        noveltyCounter.currentValue = statusData.GetRadioStatus(RadioStatusType.Novelty).value;

        // 差分を更新
        mentalCounter.diffValue = mentalDiff;
        charismaCounter.diffValue = charismaDiff;
        intellCounter.diffValue = intellDiff;
        viewerCounter.diffValue = viewerDiff;
        reputationCounter.diffValue = reputationDiff;
        attentionCounter.diffValue = attentionDiff;
        noveltyCounter.diffValue = noveltyDiff;

        StatusStructureData statusStructureData = new StatusStructureData(
            mentalDiff,
            charismaDiff,
            intellDiff,
            viewerDiff,
            reputationDiff,
            attentionDiff,
            noveltyDiff
        );
        if (isAnimation)
        {
            AdditionalEffect(statusStructureData); // ステータスの演出を開始する
            WeightAnimation(); // ウェイトアニメーションを開始する
            BonusAnimation(); // ボーナスアニメーションを開始する
        }
        else
        {
            // カウンターの値を直接更新する
            mentalCounter.SetValueCount(statusData.GetPlayerStatus(PlayerStatusType.Mental).value);
            charismaCounter.SetValueCount(statusData.GetPlayerStatus(PlayerStatusType.Charismatic).value);
            intellCounter.SetValueCount(statusData.GetPlayerStatus(PlayerStatusType.Intellectual).value);
            viewerCounter.SetValueCount(statusData.GetRadioStatus(RadioStatusType.Viewers).value);
            reputationCounter.SetValueCount(statusData.GetRadioStatus(RadioStatusType.Reputation).value);
            attentionCounter.SetValueCount(statusData.GetRadioStatus(RadioStatusType.Attention).value);
            noveltyCounter.SetValueCount(statusData.GetRadioStatus(RadioStatusType.Novelty).value);
        }

    }
    public void BonusAnimation()
    {
        RectTransform bonusRT = bonusAnimation.GetComponent<RectTransform>();
        var LDS = PlayerManager.Instance.lastDeltaStatusStructureData;
        bonusAnimation.GetComponent<Image>().DOFade(1f, 0.1f);
        bonusText.SetCount(LDS.decisionBonus, "0.00");
        bonusRT.transform.DOScaleY(1f, 0.3f);
        bonusRT.anchoredPosition = new Vector2(bonusAnimationOriginalPosition.x, bonusAnimationOriginalPosition.y - (bonusRT.sizeDelta.y / 3)); // 元の位置に戻す
        bonusRT.DOAnchorPosY(bonusAnimationOriginalPosition.y, 0.3f).OnComplete(() =>
        {
            bonusAnimation.PlayAnimationDirect(bonusDO);
        });
    }

    // ウェイト計算のアニメーションを行う
    public void WeightAnimation()
    {
        DeltaStatusStructureData lastDeltaStatusStructureData = PlayerManager.Instance.lastDeltaStatusStructureData; // 最後に計算した差分のステータス構造体データ


        viewerText1.GetTextMeshPro().rectTransform.anchoredPosition = originalViewerText1Position;
        viewerText2.GetTextMeshPro().rectTransform.anchoredPosition = originalViewerText2Position;

        reputationCounter.ReturnWeight();
        attentionCounter.ReturnWeight();
        noveltyCounter.ReturnWeight();

        foreach (var tween in weightTweens)
        {
            if (tween != null && tween.IsActive())
                tween.Kill();
        }
        weightTweens.Clear();

        // weightAnimationCoroutineが実行中の場合は停止する
        if (weightAnimationCoroutine != null)
        {
            StopCoroutine(weightAnimationCoroutine);
        }
        weightAnimationCoroutine = StartCoroutine(WeightAnimationCoroutine());
    }
    public IEnumerator WeightAnimationCoroutine()
    {
        yield return new WaitForSeconds(0.5f);

        var LDS = PlayerManager.Instance.lastDeltaStatusStructureData;
        // Noveltyのふり幅を設定する
        noveltyText.SetText($"{Mathf.Max(0f, LDS.noveltyMultiplier - 0.5f):F1} ~ {LDS.noveltyMultiplier + 0.5f:F1}");


        reputationCounter.deltaWeight.SetCount(LDS.reputationMultiplier, "0.0");
        Debug.Log($"WeightAnimationCoroutine: Reputation={LDS.reputationMultiplier}");
        reputationCounter.deltaWeight.GetTextMeshPro().DOFade(1f, 0.5f);
        attentionCounter.deltaWeight.SetCount(LDS.attentionMultiplier, "0.0");
        attentionCounter.deltaWeight.GetTextMeshPro().DOFade(1f, 0.5f);
        noveltyCounter.deltaWeight.SetCount(LDS.factorNoveltyMultiplier, "0.0");
        noveltyCounter.deltaWeight.GetTextMeshPro().DOFade(1f, 0.5f);
        bonusText.SetCount(LDS.decisionBonus, "0.00");
        bonusText.GetTextMeshPro().DOFade(1f, 0.5f);

        bonusText.GetTextMeshPro().rectTransform.anchoredPosition = bonusTextOriginalPosition;
        yield return new WaitForSeconds(1f);
        var repRT = reputationCounter.deltaWeight.GetTextMeshPro().rectTransform;
        var attRT = attentionCounter.deltaWeight.GetTextMeshPro().rectTransform;
        var novRT = noveltyCounter.deltaWeight.GetTextMeshPro().rectTransform;
        var v1RT = viewerText1.GetTextMeshPro().rectTransform;
        var v2RT = viewerText2.GetTextMeshPro().rectTransform;
        var bonusRT = bonusText.GetTextMeshPro().rectTransform;

        // レイアウトに上書きされないよう固定
        FreezeLayout(repRT, true);
        FreezeLayout(attRT, true);
        FreezeLayout(novRT, true);
        FreezeLayout(v1RT, true);
        FreezeLayout(v2RT, true);
        FreezeLayout(bonusRT, true);

        // 開始時点の表示値
        viewerText1.SetCount(LDS.baseViewers, "0");
        viewerText2.SetCount(LDS.baseViewers, "0");

        // viewerText1, 2の色を設定
        viewerText1.GetTextMeshPro().DOFade(1f, 0.5f);
        viewerText2.GetTextMeshPro().DOFade(1f, 0.5f);

        // 1) reputation → attention
        weightTweens.Add(reputationCounter.deltaWeight.GetTextMeshPro().DOFade(0f, 0.48f));
        weightTweens.Add(repRT.DOMove(attRT.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            reputationCounter.ReturnWeight(); // anchored を元に戻す
            attentionCounter.deltaWeight.SetCount(LDS.attentionMultiplier * LDS.reputationMultiplier, "0.0");
        }));
        yield return new WaitForSeconds(1f);

        // 2) attention → viewer1
        weightTweens.Add(attentionCounter.deltaWeight.GetTextMeshPro().DOFade(0f, 0.48f));
        weightTweens.Add(attRT.DOMove(v1RT.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            viewerText1.SetCount(LDS.deltaAttention, "0");
            attentionCounter.ReturnWeight();
        }));
        yield return new WaitForSeconds(0.5f);

        // 3) novelty → viewer2
        weightTweens.Add(noveltyCounter.deltaWeight.GetTextMeshPro().DOFade(0f, 0.48f));
        weightTweens.Add(novRT.DOMove(v2RT.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            viewerText2.SetCount(LDS.deltaNovelty, "0");
            noveltyCounter.ReturnWeight();
        }));
        yield return new WaitForSeconds(0.8f);

        // 4) viewer2 → viewer1
        weightTweens.Add(viewerText2.GetTextMeshPro().DOFade(0f, 0.5f));
        weightTweens.Add(v2RT.DOMove(v1RT.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            viewerText1.SetCount(LDS.deltaAttention + LDS.deltaNovelty, "0");
            viewerText1.SetFontSizeFactorSmooth(2f, 1f);
            viewerText2.SetText(" ");
        }));
        yield return new WaitForSeconds(0.7f);
        bonusAnimation.PlayAnimationDirect(bonusDO);
        // 5) bonus -> viewer1
        weightTweens.Add(bonusText.GetTextMeshPro().DOFade(0f, 0.48f));
        weightTweens.Add(bonusRT.DOMove(v1RT.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            viewerText1.SetCount(LDS.deltaTotalViewers, "0");
            bonusText.GetTextMeshPro().rectTransform.anchoredPosition = bonusTextOriginalPosition;
            bonusText.SetText(" ");
            bonusAnimation.GetComponent<Image>().DOFade(0f, 0.5f);
        }));
        yield return new WaitForSeconds(2.2f);

        // 6) viewer1 → 実カウンタ位置
        var targetRT = viewerCounter.counter.GetTextMeshPro().rectTransform;
        weightTweens.Add(v1RT.DOMove(targetRT.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            viewerCounter.counter.SetCount(PlayerManager.Instance.playerStatusData.GetRadioStatus(RadioStatusType.Viewers).value);
            viewerText1.SetText(" ");
            viewerText1.SetFontSizeFactor(1f);

            // 復帰
            FreezeLayout(repRT, false);
            FreezeLayout(attRT, false);
            FreezeLayout(novRT, false);
            FreezeLayout(v1RT, false);
            FreezeLayout(v2RT, false);
            FreezeLayout(bonusRT, false);
        }));
        LDS = PlayerManager.Instance.CalDeltaViewer(PlayerManager.Instance.playerStatusData);
        baseViewerText.SetText($"{LDS.baseViewers:F0}"); // ベースビューアーの値を設定
    }
    public void AdditionalEffect(StatusStructureData statusStructureData)
    {
        // 一番大きいオーダーと小さいオーダーを取得する
        int maxOrder = (int)Mathf.Max(mentalCounter.order, Mathf.Max(charismaCounter.order, Mathf.Max(intellCounter.order, Mathf.Max(viewerCounter.order, Mathf.Max(reputationCounter.order, Mathf.Max(attentionCounter.order, noveltyCounter.order))))));
        int minOrder = (int)Mathf.Min(mentalCounter.order, Mathf.Min(charismaCounter.order, Mathf.Min(intellCounter.order, Mathf.Min(viewerCounter.order, Mathf.Min(reputationCounter.order, Mathf.Min(attentionCounter.order, noveltyCounter.order))))));
        List<PlayerStatusEffectData> statusEffects = new List<PlayerStatusEffectData>
        {
            mentalCounter,
            charismaCounter,
            intellCounter,
            reputationCounter,
            attentionCounter,
            noveltyCounter
        };
        for (int i = minOrder; i <= maxOrder; i++)
        {
            List<PlayerStatusEffectData> effect = statusEffects.FindAll(e => e.order == i);

            StartCoroutine(StartEffect(effect, statusStructureData, i * orderWaitTime)); // 各ステータスの演出を開始する

        }

    }
    public IEnumerator StartEffect(List<PlayerStatusEffectData> effect, StatusStructureData statusStructureData, float waitTime = 0f)
    {
        if (waitTime > 0f)
            yield return new WaitForSeconds(waitTime);

        // ★ スナップショット（待機中にeffectが変わっても安全）
        var list = (effect != null) ? new List<PlayerStatusEffectData>(effect) : new List<PlayerStatusEffectData>();

        var counters = new List<(AdvanceTextCounter inst, PlayerStatusEffectData src, RectTransform instRT, RectTransform srcRT)>();

        foreach (var e in list)
        {
            if (e == null || e.counter == null) continue;
            if (Mathf.Approximately(e.diffValue, 0f)) continue;

            // 元のRectTransform
            var srcRT = e.counter.GetTextMeshPro().rectTransform;
            var parent = srcRT.parent as RectTransform;
            if (parent == null) continue;

            // ★ UIは親を付けてから生成（ローカル空間）
            var instGO = Instantiate(e.counter.gameObject, parent); // worldPositionStays=false 相当
            var inst = instGO.GetComponent<AdvanceTextCounter>();
            var instRT = inst.GetTextMeshPro().rectTransform;

            // アンカー/ピボット/スケールをコピー
            instRT.anchorMin = srcRT.anchorMin;
            instRT.anchorMax = srcRT.anchorMax;
            instRT.pivot = srcRT.pivot;
            instRT.localScale = srcRT.localScale;
            instRT.rotation = srcRT.rotation;

            // 開始位置（anchored）
            instRT.anchoredPosition = srcRT.anchoredPosition + e.diffEffectPosition;

            // 表示設定
            inst.SetFontSizeFactor(e.fontSizeFactor);
            inst.SetCount(e.diffValue);

            counters.Add((inst, e, instRT, srcRT));
        }

        yield return new WaitForSeconds(DiffCounterDuration);

        foreach (var tuple in counters)
        {
            var inst = tuple.inst;
            var e = tuple.src;
            var instRT = tuple.instRT;
            var targetRT = e.counter.GetTextMeshPro().rectTransform;

            // OnCompleteで参照が変わらないようローカル変数にキャプチャ
            var targetCounter = e.counter;
            var finalValue = e.currentValue;
            var dur = Mathf.Max(0.02f, e.duration); // 0保険

            // ★ 位置とフェードを同一シーケンスで
            var seq = DOTween.Sequence();
            seq.Join(instRT.DOAnchorPos(targetRT.anchoredPosition, dur).SetEase(Ease.OutQuad));
            seq.Join(inst.GetTextMeshPro().DOFade(0f, Mathf.Max(0.01f, dur - 0.01f)).SetEase(Ease.OutQuad));
            seq.OnComplete(() =>
            {
                // 最終値を本体に反映して複製を破棄
                targetCounter.SetCount(finalValue);
                if (inst != null) Destroy(inst.gameObject);
            });
        }
    }
    static void FreezeLayout(RectTransform rt, bool on)
    {
        if (rt == null) return;
        var le = rt.GetComponent<LayoutElement>() ?? (on ? rt.gameObject.AddComponent<LayoutElement>() : null);
        if (le != null) le.ignoreLayout = on;
    }
}
