using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class CommentData
{
    [TextArea(3, 10)]
    public string commentText; // コメントのテキスト
    public float displayAddDuration = 0f; // コメントの表示時間
    public float textSizeFactor = 1f; // コメントのテキストサイズの倍率
    public Color textColor = Color.white;
}
