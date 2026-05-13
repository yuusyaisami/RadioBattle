using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "OpenCardDetail", menuName = "GlobalActions/GlobalAction_OpenCardDetail")]
public class GlobalAction_OpenCardDetail : GlobalAction
{
    public CardData cardData;
    public bool isOpen = true;

    public override IEnumerator Execute(DialogueViewer dialogueViewer = null)
    {
        if(isOpen)
            UIManager.Instance.themeCardPanel.cardDetailDisplay.SetCardData(cardData);
        else
            UIManager.Instance.themeCardPanel.cardDetailDisplay.SetCardData(null);
        yield return null;
    }
}
