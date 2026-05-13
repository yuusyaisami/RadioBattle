using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "SetTheme", menuName = "GlobalActions/Theme/SetTheme", order = 1)]
public class GlobalAction_SetTheme : GlobalAction
{
    public string themeText;

    public override IEnumerator Execute(DialogueViewer dialogueViewer)
    {
        // テーマテキストを設定する処理
        GlobalEventManager.Instance.TriggerOnThemeText(themeText);
        yield return null;
    }
}
