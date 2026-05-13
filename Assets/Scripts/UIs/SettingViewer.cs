using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class SettingViewer : MonoBehaviour
{
    public Slider seSlider; // SE音量スライダー
    public Slider bgmSlider; // BGM音量スライダー
    public Slider gameTurnSlider; // 視覚的に現在のゲームの進行を示すスライダー
    public Toggle fullscreenToggle; // フルスクリーン切替トグル
    public AdvanceUICustomAction customAction; // カスタムアクション
    public AdvanceUIButton closeButton; // 閉じるボタン
    public AdvanceUIButton returnTitleButton; // タイトルに戻るボタン
    private void Start()
    {
        // スライダーとトグルの初期値を設定
        seSlider.value = SoundManager.Instance.GetSEVolumeFactor();
        bgmSlider.value = SoundManager.Instance.GetBackgroundMusicVolumeFactor();
        //fullscreenToggle.isOn = Screen.fullScreen;
        // ボタンのイベントリスナーを設定
        closeButton.AddClickListener(CloseSettingMenu);
        seSlider.onValueChanged.AddListener(SEBarValueChanged);
        bgmSlider.onValueChanged.AddListener(BGMBarValueChanged);
        returnTitleButton.AddClickListener(() => StartCoroutine(ReturnToTitleCoroutine()));
    }
    public IEnumerator ReturnToTitleCoroutine()
    {
        Time.timeScale = 1f; // ゲームの時間を通常に戻す
        CameraManager.Instance.cameraEffects.SetCantFade(false); // フェードをキャンセルできるように設定
        CameraManager.Instance.cameraEffects.StartFadeCustom(1f, 1f);
        CameraManager.Instance.cameraEffects.SetCantFade(true); // 再度キャンセルできないように設定

        yield return new WaitForSecondsRealtime(1f);

        SceneManager.LoadSceneAsync("TitleScene");
    }
    private void SEBarValueChanged(float value)
    {
        // SE音量スライダーの値が変更されたときの処理
        SoundManager.Instance.SetSEVolumeFactor(value); // SE音量を設定
    }
    private void BGMBarValueChanged(float value)
    {
        // BGM音量スライダーの値が変更されたときの処理
        SoundManager.Instance.SetBackgroundMusicVolumeFactor(value); // BGM音量を設定
    }
    public void OpenSettingMenu()
    {
        // 設定メニューを開く処理
        gameTurnSlider.value = AllGameManager.Instance.currentTurnCount / AllGameManager.Instance.maxTurnCount;
    }
    public void CloseSettingMenu()
    {
        UIManager.Instance.HideSettingMenu();
    }
}
