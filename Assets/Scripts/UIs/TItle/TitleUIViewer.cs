using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class TitleUIViewer : MonoBehaviour
{
    public AdvanceTextTypewriter pressAnyKeyText;
    public GameTitleViewer gameTitleViewer;
    public CardsViewer cardsViewer;
    public TitleSettingViewer settingViewer;
    private RectTransform rectTransform;
    bool isInitialized = false;
    private Vector2 titleCameraPos;
    public Vector2 settingCameraPos;

    public SoundEffectData bgmSoundEffect;

    private void Start()
    {
        pressAnyKeyText.SetText("Press Click");
        rectTransform = GetComponent<RectTransform>();
        titleCameraPos = CameraManager.Instance.mainCamera.transform.position;

    }
    private void Update()
    {
        if (InputManager.Instance.IsClickDown() && !isInitialized)
        {
            isInitialized = true;
            gameTitleViewer.TitleGameStart();
            Initialize();
            SoundManager.Instance.PlayBackgroundMusic(bgmSoundEffect);
        }
    }
    private void Initialize()
    {
        pressAnyKeyText.GetTextMeshPro().DOFade(0f, 0.5f);
        StartCoroutine(Easing.DelayAction(2f, () => cardsViewer.SetupCardButtons()));
    }

    public void MoveToScene(TitleCardType cardType, System.Action onComplete = null)
    {
        if (cardType == TitleCardType.None)
        {
            rectTransform.DOAnchorPosX(0f, 0.6f).OnComplete(() =>
            {
                onComplete?.Invoke();
            });
            CameraManager.Instance.MoveToPosition(titleCameraPos, 0.5f);
            cardsViewer.Interactable(true);
        }
        if (cardType == TitleCardType.Setting)
        {
            // Implement scene transition logic here
            rectTransform.DOAnchorPosX(-800, 0.6f).OnComplete(() =>
            {
                cardsViewer.titleDialogueViewer.ShowDialogue(" ");
                onComplete?.Invoke();
            });
            CameraManager.Instance.MoveToPosition(settingCameraPos, 0.5f);
            settingViewer.ShowSetting();
        }
        if (cardType == TitleCardType.Start)
        {
            // フェードアウト
            // 先にゲームSceneをロード

            CameraManager.Instance.cameraEffects.FadeOut(1f);
            InputManager.isTutorial = false; // チュートリアルフラグを立てる
            // フェードが終わる頃にロード
            StartCoroutine(Easing.DelayAction(1f, () =>
            {
                SceneManager.LoadSceneAsync("GameScene", LoadSceneMode.Single);
            }));
        }
        if (cardType == TitleCardType.Tutorial)
        {
            // フェードアウト
            CameraManager.Instance.cameraEffects.FadeOut(1f);
            InputManager.isTutorial = true; // チュートリアルフラグを立てる
            // フェードが終わる頃にロード
            StartCoroutine(Easing.DelayAction(1f, () =>
            {
                SceneManager.LoadSceneAsync("GameScene", LoadSceneMode.Single);
            }));
        }
    }
}
