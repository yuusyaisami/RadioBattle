using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingManager : MonoBehaviour
{
    // 設定マネージャーの実装

    public static SettingManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public bool isOpenSettingMenu = false; // 設定メニューが開いているかどうか

    public void OpenSettingMenu()
    {
        // 設定メニューを開く処理
        isOpenSettingMenu = true;
        Time.timeScale = 0f; // ゲームを一時停止
        GlobalEventManager.Instance.TriggerOnPauseBackgroundMusic(); // 背景音楽を停止
        
    }
    public void CloseSettingMenu()
    {
        // 設定メニューを閉じる処理
        isOpenSettingMenu = false;
        Time.timeScale = 1f; // ゲームを再開
        GlobalEventManager.Instance.TriggerOnResumeBackgroundMusic(); // 背景音楽を再生
    }
}
