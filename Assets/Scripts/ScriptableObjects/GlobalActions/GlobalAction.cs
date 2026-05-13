using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class GlobalAction : ScriptableObject
{
    protected bool IsCanceled { get; private set; }
    public virtual IEnumerator Execute(DialogueViewer dialogueViewer = null)
    {
        IsCanceled = false;
        // デフォルトの実行処理
        yield return null;
    }
    public virtual void OnCancel()
    {
        // キャンセル時の処理
        IsCanceled = true;
    }
}
