using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector; // Odinの名前空間を追加

[CreateAssetMenu(fileName = "TalkData", menuName = "TalkData", order = 1)]
public class TalkData : ScriptableObject
{
    [Title("キャラクター設定")]
    public EntityType entityType; // キャラクター名

    [Title("セリフ内容")]
    [TextArea(3, 10)]
    [LabelText("セリフ本文")]
    [HideLabel, MultiLineProperty(5)]
    public string dialogueText; // セリフ

    [LabelText("タイプ速度(秒/文字)")]
    [Range(0.01f, 0.2f)]
    public float dialogueSpeed = 0.05f; // タイプライター速度

    [LabelText("初期位置")]
    [HorizontalGroup("Position", 60)]
    [HideLabel]
    public Vector3 dialogueInitPosition = new Vector3(10, 0, 0);

    [LabelText("文字サイズ倍率")]
    [Range(0.5f, 2.0f)]
    public float dialogueSizeFactor = 1.0f; // セリフのサイズ

    [LabelText("演出後遅延(秒)")]
    [Range(0, 2f)]
    public float delayTalk = 0f;

    [LabelText("表示位置タイプ")]
    public TextPositionType textPositionType = TextPositionType.None;
    [LabelText("選択されたキャラクターにカメラが移動します")]
    public bool isMoveCameraToCharacter = false; // キャラクターにカメラを移動するか
    [LabelText("キャラクターへのズーム")]
    public bool isForcusOnCharacter = false; // キャラクターにフォーカスするか

    [Title("開始時グローバルアクション")]
    public List<GlobalAction> startGlobalActions;

    [Title("終了時グローバルアクション")]
    public List<GlobalAction> endGlobalActions;

    [Title("次の会話に移ったときのグローバルアクション")]
    public List<GlobalAction> nextGlobalActions;

    [Title("コメント定義 Common")]
    public CommentDefinition commentDefinitions;
    // その場でのコメントをかける
    [Title("コメント定義 Specific")]
    [TableList(AlwaysExpanded = false)]
    public List<CommentData> commentDataList;
}
