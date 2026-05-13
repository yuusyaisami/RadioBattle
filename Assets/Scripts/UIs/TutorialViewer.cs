using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialViewer : MonoBehaviour
{
    public Image tutorialImage;
    private void Start()
    {
        GlobalEventManager.Instance.OnCustomEvent += HandleCustomEvent;
    }


    private void HandleCustomEvent(string eventName)
    {
        // カスタムイベントの処理
        switch (eventName)
        {
            case "ShowViewer":
                Sprite viewer = UIManager.Instance.statusIconMap.GetRadioStatusIcon(RadioStatusType.Viewers);
                tutorialImage.sprite = viewer;
                break;
            case "ShowAttention":
                Sprite attention = UIManager.Instance.statusIconMap.GetRadioStatusIcon(RadioStatusType.Attention);
                tutorialImage.sprite = attention;
                break;
            case "ShowNovelty":
                Sprite novelty = UIManager.Instance.statusIconMap.GetRadioStatusIcon(RadioStatusType.Novelty);
                tutorialImage.sprite = novelty;
                break;
            case "ShowReputation":
                Sprite reputation = UIManager.Instance.statusIconMap.GetRadioStatusIcon(RadioStatusType.Reputation);
                tutorialImage.sprite = reputation;
                break;
            case "ShowCharisma":
                Sprite charisma = UIManager.Instance.statusIconMap.GetPlayerStatusIcon(PlayerStatusType.Charismatic);
                tutorialImage.sprite = charisma;
                break;
            case "ShowIntelligence":
                Sprite intelligence = UIManager.Instance.statusIconMap.GetPlayerStatusIcon(PlayerStatusType.Intellectual);
                tutorialImage.sprite = intelligence;
                break;
            case "ShowMental":
                Sprite mental = UIManager.Instance.statusIconMap.GetPlayerStatusIcon(PlayerStatusType.Mental);
                tutorialImage.sprite = mental;
                break;
            case "HideIcon":
                tutorialImage.sprite = UIManager.Instance.defaultImage; // デフォルトの画像を設定   
                break;
        }
    }

}
