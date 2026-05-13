using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using DG.Tweening;
[System.Serializable]
public class StatusSetValue
{
    public Image statusIcon; // ステータスアイコン
    public AdvanceTextTypewriter statusCounter; // ステータスカウンター

    public Image statusToIcon; // ステータスアイコンの画像
    public Image statusArrowIcon; // ステータス矢印アイコンの画像
    public Image statusFromIcon; // ステータスアイコンの画像
    public AdvanceTextTypewriter statusText; // ステータスのテキスト
}
public class CardDetailDisplay : MonoBehaviour
{
    public CardType cardType; // カードの種類
    public CardData cardData; // 表示するカードデータ
    private RectTransform rectTransform; // このカードのRectTransform
    public Vector2 originalPosition; // 元の位置
    public AdvanceText cardNameText; // カード名のテキスト
    public AdvanceText cardDescriptionText; // カード説明のテキスト
    public AdvanceText cardCountText; // カードの枚数を表示するテキスト
    public List<StatusSetValue> statusValues; // ステータスのリスト (カリスマ +1など)
    public UIAnimation bookAnimation; // カードのアニメーション
    public AnimationData openAnimationData; // 開くアニメーションデータ
    public AnimationData closeAnimationData; // 閉じるアニメーションデータ
    public AnimationData nextAnimationData; // 次のページアニメーションデータ
    private Coroutine updateDisplayCoroutine; // 表示更新のコルーチン

    public SoundEffectData openSoundData; // 開くときの効果音データ
    public SoundEffectData closeSoundData;
    public SoundEffectData nextSoundData; // 次のページの効果音データ
    public Image underLineImage; // カードの下線画像
    public CardDisplay prefab; // 参照したいだけ
    public bool isBookView = false; // ブックビューかどうか
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalPosition = rectTransform.anchoredPosition;
    }
    // カードデータを設定する
    public void SetCardData(CardData data)
    {
        // 本が開いるのが必要かどうか
        float delay = 0f; // アニメーションの遅延時間
        bool isNeedOpen = data != null;
        if (isNeedOpen != isBookView)
        {
            // 本の開閉アニメーションを再生
            isBookView = isNeedOpen;
            if (isBookView)
            {
                GlobalEventManager.Instance.TriggerOnPlaySoundEffect(openSoundData); // 開くときの効果音を再生
                bookAnimation.PlayAnimationDirect(openAnimationData);
                ClearDisplay(); // 表示をクリア
                delay = openAnimationData.GetAnimationDuration(); // 開くアニメーションの時間を遅延に設定
            }
            else
            {
                GlobalEventManager.Instance.TriggerOnPlaySoundEffect(closeSoundData); // 閉じるときの効果音を再生
                bookAnimation.PlayAnimationDirect(closeAnimationData);
            }
        }
        else if (cardData != data)
        {
            GlobalEventManager.Instance.TriggerOnPlaySoundEffect(nextSoundData); // 次のページの効果音を再生
            bookAnimation.PlayAnimationDirect(nextAnimationData); // 次のページアニメーション
            ClearDisplay(); // 表示をクリア
            delay = nextAnimationData.GetAnimationDuration(); // 次のページアニメーションの時間を遅延に設定
        }
        cardData = data;
        StartDelayedUpdateDisplay(delay); // 指定した時間後に表示を更新
    }
    private void StartDelayedUpdateDisplay(float delay)
    {
        if (updateDisplayCoroutine != null)
        {
            StopCoroutine(updateDisplayCoroutine);
            updateDisplayCoroutine = null;
        }
        if (delay > 0f)
        {
            updateDisplayCoroutine = StartCoroutine(DelayUpdateDisplay(delay)); // 指定した時間後に表示を更新
        }
        else
        {
            UpdateDisplay(); // すぐに表示を更新
        }
    }
    private IEnumerator DelayUpdateDisplay(float delay)
    {
        // 本の開閉アニメーションの都合上
        yield return new WaitForSeconds(delay);
        UpdateDisplay();
    }
    private void ClearDisplay()
    {
        cardNameText.SetText(" ");
        cardDescriptionText.SetText(" ");
        cardCountText.SetText(" ");
        underLineImage.DOFade(0f, 0.1f); // 下線をフェードアウト
        underLineImage.color = Color.black; // 色を白に戻す
        foreach (var statusValue in statusValues)
        {
            statusValue.statusIcon.sprite = UIManager.Instance.defaultImage; // デフォルトのアイコンに設定
            statusValue.statusCounter.SetText(" ");

            statusValue.statusToIcon.sprite = UIManager.Instance.statusIconMap.GetDefaultIcon(); // デフォルトのアイコンに設定
            statusValue.statusArrowIcon.sprite = UIManager.Instance.statusIconMap.GetDefaultIcon(); // デフォルトのアイコンに設定
            statusValue.statusFromIcon.sprite = UIManager.Instance.statusIconMap.GetDefaultIcon();
            statusValue.statusText.SetText(" ");
        }
    }
    // カードの表示を更新する
    private void UpdateDisplay()
    {
        if (cardData == null)

        {
            ClearDisplay();
        }
        else
        {
            underLineImage.DOFade(0.7f, 0.1f); // 下線をフェードアウト
            if (cardData is AdjectiveCardData adjectiveCard)
            {
                CardTypeMaterialColorSet set = prefab.cardTypeMaterialColors.Find(x => x.cardType == adjectiveCard.adjectiveCardType); // AdjectiveCardData
               underLineImage.color = set.color * 0.6f;
            }
            else if (cardData is ThemeCardData themeCard)
            {
                if (themeCard.cardOptionColor != Color.white)
                    underLineImage.color = themeCard.cardOptionColor * 0.6f;
                else
                {
                    CardTypeMaterialColorSet set = prefab.cardTypeMaterialColors.Find(x => x.cardType == themeCard.effectCardType); // AdjectiveCardDataの色を取得
                    underLineImage.color = set.color * 0.6f;
                }
            }
            cardNameText.SetText(cardData.cardName);
            cardDescriptionText.SetText(cardData.description);
            cardCountText.SetText($"{cardData.count}");
            StatusEffectData statusEffectData = cardData.statusEffectData;
            // まずはプレイヤー関連のstatusの影響を描く
            int i = 0;
            int c = 0;
            while (true)
            {
                if (i >= statusValues.Count || c >= statusEffectData.playerEffects.Count) break;
                StatusSetValue statusSetValue = statusValues[i];
                statusSetValue.statusIcon.sprite = UIManager.Instance.statusIconMap.GetPlayerStatusIcon(statusEffectData.playerEffects[c].status);
                statusSetValue.statusCounter.SetText(statusEffectData.playerEffects[c].baseAmount.ToString());
                c++;
                i++;
            }
            // 次に、ラジオ関連のstatusの影響を描く
            int r = 0;
            while (true)
            {
                if (i >= statusValues.Count || r >= statusEffectData.radioEffects.Count) break;
                StatusSetValue statusSetValue = statusValues[i];
                statusSetValue.statusIcon.sprite = UIManager.Instance.statusIconMap.GetRadioStatusIcon(statusEffectData.radioEffects[r].status);
                statusSetValue.statusCounter.SetText(statusEffectData.radioEffects[r].baseAmount.ToString());
                r++;
                i++;
            }
            // 最後に, radioMultiplierWeightEffectsの影響を描く
            List<PlayerMultiplierWeightEffect> radioMultiplierWeightEffects = statusEffectData.radioMultiplierWeightEffects.viewerEffect;
            List<PlayerMultiplierWeightEffect> reputationMultiplierWeightEffects = statusEffectData.radioMultiplierWeightEffects.reputationEffect;
            List<PlayerMultiplierWeightEffect> attentionMultiplierWeightEffects = statusEffectData.radioMultiplierWeightEffects.attentionEffect;
            List<PlayerMultiplierWeightEffect> noveltyMultiplierWeightEffects = statusEffectData.radioMultiplierWeightEffects.noveltyEffect;
            List<List<PlayerMultiplierWeightEffect>> allEffects = new List<List<PlayerMultiplierWeightEffect>>{ radioMultiplierWeightEffects, reputationMultiplierWeightEffects, attentionMultiplierWeightEffects, noveltyMultiplierWeightEffects };
            List<RadioStatusType> radioStatusTypes = new List<RadioStatusType> { RadioStatusType.Viewers, RadioStatusType.Reputation, RadioStatusType.Attention, RadioStatusType.Novelty };

            for (int j = 0; j < allEffects.Count; j++)
            {
                if (i >= statusValues.Count) break;
                StatusSetValue statusSetValue = statusValues[i];
                if (statusSetValue == null || allEffects[j].Count == 0) continue;
                statusSetValue.statusArrowIcon.sprite = UIManager.Instance.statusIconMap.GetArrowIcon();
                for (int k = 0; k < allEffects[j].Count; k++)
                {
                    PlayerMultiplierWeightEffect weight = allEffects[j][k];
                    
                    statusSetValue.statusToIcon.sprite = UIManager.Instance.statusIconMap.GetRadioStatusIcon(radioStatusTypes[j]);
                    statusSetValue.statusFromIcon.sprite = UIManager.Instance.statusIconMap.GetPlayerStatusIcon(weight.status);
                    statusSetValue.statusText.SetText($"x{weight.weight.ToString("F1")}");
                }
                i++;
            }
        }
        rectTransform.anchoredPosition = originalPosition; // 元の位置に戻す


    }
}