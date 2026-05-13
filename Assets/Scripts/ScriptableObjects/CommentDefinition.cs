using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

[CreateAssetMenu(fileName = "CommentDefinition", menuName = "CommentDefinition", order = 1)]
public class CommentDefinition : ScriptableObject
{
    // コメントの定義をここに追加
    [Title("コメント定義")]
    public List<CommentData> comments; // コメントデータのリスト
}
