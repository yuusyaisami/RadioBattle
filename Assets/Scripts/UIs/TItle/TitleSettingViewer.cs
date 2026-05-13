using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class TitleSettingViewer : MonoBehaviour
{
    public Slider seSlider;
    public Slider bgmSlider;

    public AdvanceUIButton testSEBtn;
    public AdvanceUIButton returnTitle;

    public TitleUIViewer titleUIViewer;

    public UIAnimation testSoundEffectAnimation;
    public AnimationData testSoundAnimationData;
    public SoundEffectData testSoundEffect;

    public SpriteAnimation makiAnim;
    public AnimationData makiIdle;
    public AnimationData makiTalk;
    public AdvanceUIButton makiBtn;
    [TextArea]
    public List<string> makiDialogues;
    public AdvanceTextTypewriter makiText;
    public float talkTime = 0f;


    public void ShowSetting()
    {
        seSlider.value = SoundManager.Instance.GetSEVolumeFactor();
        bgmSlider.value = SoundManager.Instance.GetBackgroundMusicVolumeFactor();

        makiAnim.PlayAnimationDirect(makiIdle);

        testSEBtn.isInteractable = true;
        returnTitle.isInteractable = true;

        makiBtn.AddClickListener(OnMakiButtonClicked);
    }

    private void OnMakiButtonClicked()
    {
        if(talkTime < 3f)
        {
            return; // 3秒以内は再度クリックできない
        }
        talkTime = 0f; // タイマーをリセット
        // ランダムなセリフを選んで再生
        int randomIndex = Random.Range(0, makiDialogues.Count);
        string dialogue = makiDialogues[randomIndex];
        makiAnim.PlayAnimationDirect(makiTalk);
        makiText.SetTextInAction(dialogue, () => makiAnim.PlayAnimationDirect(makiIdle), () => SoundManager.Instance.PlayVoice(EntityType.Maki));
    }
    private void Update()
    {
        talkTime += Time.deltaTime;
    }
    private void Start()
    {
        seSlider.onValueChanged.AddListener(OnSESliderValueChanged);
        bgmSlider.onValueChanged.AddListener(OnBGMSliderValueChanged);
        testSEBtn.AddClickListener(OnTestSEButtonClicked);
        returnTitle.AddClickListener(OnReturnTitleClicked);
    }

    private void OnSESliderValueChanged(float value)
    {
        SoundManager.Instance.SetSEVolumeFactor(value); // SE音量を設定
    }

    private void OnBGMSliderValueChanged(float value)
    {
        SoundManager.Instance.SetBackgroundMusicVolumeFactor(value); // BGM音量を設定
    }

    private void OnTestSEButtonClicked()
    {
        testSoundEffectAnimation.PlayAnimationDirect(testSoundAnimationData);
        SoundManager.Instance.PlaySE(testSoundEffect);
    }

    private void OnReturnTitleClicked()
    {
        returnTitle.isInteractable = false; // ボタンを無効化
        titleUIViewer.MoveToScene(TitleCardType.None);
        makiAnim.PlayAnimationDirect(makiIdle);
        makiText.SetTextInAction(" ", null, null);
        talkTime = 3f; // タイマーをリセット
    }

}
