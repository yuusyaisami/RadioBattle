using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using Unityroom.Client;
public enum ResultsType {
    Z,
    S,
    A,
    B,
    C,
}
[System.Serializable]
public class ResultsTypes
{
    public ResultsType type;
    public float thanViewer;
    public AnimationData resultImage; // 結果の画像
    public List<TalkData> globalActions; // 関連するグローバルアクション
}
public class ResultsViewer : MonoBehaviour
{
    [Header("Unityroom Settings")]
    [SerializeField] private string unityroomHmacKey = "tQOnxOIv6GKVHwUrIzbJ6XsFYZfxzySq80CnFF6SxzALEwreX39c7vwiUv+HIYMUg/mIDO34zPOEzJV0aHAzDQ==";
    [SerializeField] private int scoreboardId = 1;   // Unityroom側で作成したID

    private UnityroomClient _unityroomClient;
    public List<LightController> light2DObjects; // Light2Dオブジェクトのリスト
    public LightController onAirLight; // OnAir用のLight2Dオブジェクト
    public SpriteRenderer onAirSpriteRenderer; // OnAirのSpriteRenderer
    public Sprite offAirSprite; // OffAirのSprite

    public List<ResultsTypes> resultsTypes;
    private ResultsType currentResultType;
    public AdvanceTextCounter currentViewersText;
    public AdvanceTextTypewriter viewersText;
    public AdvanceUIButton returnButton; // タイトルに戻るボタン
    public AdvanceUIButton retryButton; // リトライボタン
    public UIAnimation resultsAnimation; // 結果のアニメーション
    public SoundEffectData resultsASound; // 結果のサウンド
    public SoundEffectData resultsBSound; // 結果のサウンド
    public SoundEffectData resultsCSound; // 結果のサウンド
    private void Start()
    {
        _unityroomClient = new UnityroomClient { HmacKey = unityroomHmacKey };

        returnButton.gameObject.SetActive(false); // タイトルに戻るボタンを非表示
        retryButton.gameObject.SetActive(false); // リトライボタンを非表示
        currentViewersText.gameObject.SetActive(false); // 現在の結果テキストを非表示
        viewersText.gameObject.SetActive(false); // 視聴者数テキストを非表示

    }
    private async Task SendViewersToUnityroomAsync(long viewers)
    {
        // Web送信：await必須（例外で落ちないようにtry-catch）
        try
        {
            var res = await _unityroomClient.Scoreboards.SendAsync(new() {
                    ScoreboardId = scoreboardId,
                    Score = viewers
                });

            if (res.ScoreUpdated)
                Debug.Log($"[Unityroom] ハイスコア更新: {viewers}");
            else
                Debug.Log($"[Unityroom] 送信済み。既存ハイスコア据え置き: {viewers}");
        }
        catch (UnityroomApiException e)
        {
            Debug.LogError($"[Unityroom] 送信失敗: {e.ErrorType} {e.Message}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Unityroom] 送信失敗(想定外): {e}");
        }
    }
    private void OnDestroy()
    {
        _unityroomClient?.Dispose();
    }
    public void StartResultsView()
    {
        currentViewersText.gameObject.SetActive(true); // 現在の結果テキストを表示
        viewersText.gameObject.SetActive(true); // 視聴者数テキストを表示
        onAirLight.StartSmoothIntensityChange(0f, 1f);
        onAirLight.Light2DComponent.color = Color.white; // OnAirの色を白に設定
        onAirSpriteRenderer.sprite = offAirSprite; // OnAirのSpriteをOffAirのSpriteに設定
        CameraManager.Instance.cameraEffects.StartFadeCustom(0.8f, 1f);
        CameraManager.Instance.cameraEffects.SetCantFade(true); // フェードをキャンセルできないように設定
        SoundManager.Instance.StopBackgroundMusic();
        float viewer = PlayerManager.Instance.playerStatusData.GetRadioStatus(RadioStatusType.Viewers).value;
        currentResultType = CalResults(viewer);

        _ = SendViewersToUnityroomAsync((long)Mathf.Max(0f, Mathf.Floor(viewer)));
        StartCoroutine(StartResultsViewCoroutine());

    }
    public void StartReturnToTitle()
    {
        CameraManager.Instance.cameraEffects.SetCantFade(false); // フェードをキャンセルできるように設定
        CameraManager.Instance.cameraEffects.StartFadeCustom(1f, 1f);
        CameraManager.Instance.cameraEffects.SetCantFade(true); // 再度キャンセルできないように設定

        StartCoroutine(Easing.DelayAction(1f, () => SceneManager.LoadSceneAsync("TitleScene")));
    }
    public void StartRetryGame()
    {
        CameraManager.Instance.cameraEffects.SetCantFade(false); // フェードをキャンセルできるように設定
        CameraManager.Instance.cameraEffects.StartFadeCustom(1f, 1f);
        CameraManager.Instance.cameraEffects.SetCantFade(true); // 再度キャンセルできないように設定

        StartCoroutine(Easing.DelayAction(1f, () => SceneManager.LoadSceneAsync("GameScene")));
    }
    public IEnumerator StartResultsViewCoroutine()
    {
        yield return new WaitForSeconds(1f); // 少し待つ
        viewersText.SetText("Total Viewers");
        currentViewersText.SetText("0");
        yield return new WaitForSeconds(1f);
        currentViewersText.SetText(PlayerManager.Instance.playerStatusData.GetRadioStatus(RadioStatusType.Viewers).value.ToString("F0") + "");
        yield return new WaitForSeconds(1f);
        AnimationData resultImage = resultsTypes.Find(x => x.type == currentResultType).resultImage;

        resultsAnimation.PlayAnimationDirect(resultImage);
        CameraManager.Instance.ShakeCamera(0.5f, 0.5f);
        SoundManager.Instance.PlaySE(currentResultType switch
        {
            ResultsType.A => resultsASound,
            ResultsType.B => resultsBSound,
            ResultsType.C => resultsCSound,
            _ => null
        });
        yield return new WaitForSeconds(resultImage.GetAnimationDuration() + 0.5f);
        List<TalkData> globalActions = resultsTypes.Find(x => x.type == currentResultType).globalActions;
        if (globalActions != null && globalActions.Count > 0)
        {
            TalkData startAction = globalActions[UnityEngine.Random.Range(0, globalActions.Count)];
            StartCoroutine(UIManager.Instance.dialoguePanel.SetDialogue(startAction));
        }
        returnButton.gameObject.SetActive(true); // タイトルに戻るボタンを表示
        retryButton.gameObject.SetActive(true); // リトライボタンを表示
        returnButton.AddClickListener(() =>
        {
            // タイトルに戻るボタンがクリックされたときの処理
            StartReturnToTitle();
        });
        retryButton.AddClickListener(() =>
        {
            // リトライボタンがクリックされたときの処理
            StartRetryGame();
        });

    }
    public ResultsType CalResults(float viewer)
    {
        foreach (ResultsTypes resultType in resultsTypes)
        {
            if (viewer >= resultType.thanViewer)
            {
                return resultType.type;
            }
        }
        return ResultsType.C; // すべての閾値を超えた場合はC
    }
}
