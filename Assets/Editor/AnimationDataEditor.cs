using UnityEngine;
using UnityEditor;
using UnityEditorInternal;

[CustomEditor(typeof(AnimationData))]
public class AnimationDataEditor : Editor
{
    private ReorderableList frameList;
    private SerializedProperty framesProperty;
    private Sprite selectedSprite;
    // 再生用
    private bool isPlaying = false;
    private bool eventFoldout = true; // 初期状態は展開

    private float previewTime = 0f;
    private int currentPreviewIndex = 0;

    private void OnEnable()
    {
        framesProperty = serializedObject.FindProperty("frames");

        frameList = new ReorderableList(serializedObject, framesProperty, true, true, true, true);

        frameList.drawHeaderCallback = rect =>
        {
            EditorGUI.LabelField(rect, "アニメーションフレーム");
        };


        frameList.elementHeightCallback = index =>
        {
            SerializedProperty element = framesProperty.GetArrayElementAtIndex(index);
            SerializedProperty triggerEventsProp = element.FindPropertyRelative("triggerEvents");

            // 基本高さ＋イベントリストの高さ
            float lineHeight = EditorGUIUtility.singleLineHeight + 3;
            float eventHeight = (triggerEventsProp.arraySize > 1 ? triggerEventsProp.arraySize - 1 : 0) * lineHeight;

            return lineHeight + eventHeight; // sprite + duration + イベントリスト
        };

        frameList.drawElementCallback = (rect, index, isActive, isFocused) =>
        {
            SerializedProperty element = framesProperty.GetArrayElementAtIndex(index);
            rect.y += 1;
            float width = rect.width;
            float spacing = 5f;

            // Spriteの設定
            float spriteWidth = 70f;
            EditorGUI.PropertyField(new Rect(rect.x, rect.y, spriteWidth, EditorGUIUtility.singleLineHeight),
                                    element.FindPropertyRelative("sprite"), GUIContent.none);

            // Durationの設定
            float durationWidth = 35f;
            EditorGUI.LabelField(new Rect(rect.x + spriteWidth + spacing, rect.y, 40, EditorGUIUtility.singleLineHeight), "時間");
            EditorGUI.PropertyField(new Rect(rect.x + spriteWidth + spacing + 32, rect.y, durationWidth, EditorGUIUtility.singleLineHeight),
                                    element.FindPropertyRelative("duration"), GUIContent.none);

            // headWaitFrameの設定
            EditorGUI.LabelField(new Rect(rect.x + spriteWidth + spacing + durationWidth + 36, rect.y, 60, EditorGUIUtility.singleLineHeight), "frame");
            EditorGUI.PropertyField(new Rect(rect.x + spriteWidth + spacing + durationWidth + 78, rect.y, 25, EditorGUIUtility.singleLineHeight),
                                    element.FindPropertyRelative("headWaitFrame"), GUIContent.none);

            // イベントリストの設定
            SerializedProperty triggerEventsProp = element.FindPropertyRelative("triggerEvents");

            float eventListStartY = rect.y;
            EditorGUI.indentLevel++;
            for (int i = 0; i < triggerEventsProp.arraySize; i++)
            {
                SerializedProperty eventProp = triggerEventsProp.GetArrayElementAtIndex(i);
                float eventY = eventListStartY + i * (EditorGUIUtility.singleLineHeight);

                EditorGUI.PropertyField(new Rect(rect.x + spriteWidth + 157f, eventY, width - 250, EditorGUIUtility.singleLineHeight),
                                        eventProp, GUIContent.none);

                // 削除ボタン
                if (GUI.Button(new Rect(rect.x + width - 20, eventY, 20, EditorGUIUtility.singleLineHeight), "-"))
                {
                    triggerEventsProp.DeleteArrayElementAtIndex(i);
                    break;
                }
            }
            // 追加ボタン
            float addY = 0f;
            if (triggerEventsProp.arraySize == 1 || triggerEventsProp.arraySize == 0)
            {
                addY = eventListStartY;
            }
            else
            {
                addY = rect.y + EditorGUIUtility.singleLineHeight + (triggerEventsProp.arraySize - 2) * (EditorGUIUtility.singleLineHeight);
            }
            float minWidth = 20f; // 最低保証したい幅
            if (GUI.Button(new Rect(rect.x + spriteWidth + 147, addY, minWidth, EditorGUIUtility.singleLineHeight), "＋"))
            {
                triggerEventsProp.InsertArrayElementAtIndex(triggerEventsProp.arraySize);
            }
            EditorGUI.indentLevel--;
        };
        // 選ばれているスプライトを取得するためのイベント
        frameList.onSelectCallback = list =>
        {
            if (list.index >= 0 && list.index < framesProperty.arraySize)
            {
                SerializedProperty element = framesProperty.GetArrayElementAtIndex(list.index);
                selectedSprite = element.FindPropertyRelative("sprite").objectReferenceValue as Sprite;
            }
        };

        // アニメ再生時にエディタ更新
        EditorApplication.update -= AnimationPreviewUpdate;
        EditorApplication.update += AnimationPreviewUpdate;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // ---【プレビュー部】---
        EditorGUILayout.LabelField("【アニメーション プレビュー】", EditorStyles.boldLabel);

        Rect previewRect = GUILayoutUtility.GetRect(90, 90, GUILayout.ExpandWidth(false));
        GUI.Box(previewRect, GUIContent.none);

        // 選択中または再生中のSprite取得
        Sprite drawSprite = selectedSprite;
        var animData = (AnimationData)target;
        if (isPlaying && animData.frames != null && animData.frames.Length > 0)
        {
            if (currentPreviewIndex >= 0 && currentPreviewIndex < animData.frames.Length)
                drawSprite = animData.frames[currentPreviewIndex].sprite;
        }

        if (drawSprite != null)
        {
            Texture2D tex = drawSprite.texture;
            Rect texRect = drawSprite.rect;
            Rect uv = new Rect(
                texRect.x / tex.width, texRect.y / tex.height,
                texRect.width / tex.width, texRect.height / tex.height
            );
            GUI.DrawTextureWithTexCoords(previewRect, tex, uv, true);
        }

        GUILayout.BeginHorizontal();
        if (!isPlaying)
        {
            if (GUILayout.Button("▶ 再生"))
            {
                isPlaying = true;
                previewTime = 0f;
                currentPreviewIndex = 0;
            }
        }
        else
        {
            if (GUILayout.Button("■ 停止"))
            {
                isPlaying = false;
            }
        }
        GUILayout.EndHorizontal();

        EditorGUILayout.Space();

        // ---【通常Inspector部】---
        EditorGUILayout.PropertyField(serializedObject.FindProperty("animationName"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("fps"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("loop"));
        //　以下二つは折り畳み
        eventFoldout = EditorGUILayout.Foldout(eventFoldout, "イベント", true); // trueで矢印付き太字

        if (eventFoldout)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("canceledEventName"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("endEventName"));
        }
        EditorGUILayout.Space();

        frameList.DoLayoutList();

        serializedObject.ApplyModifiedProperties();
    }

    // 再生処理
    private void AnimationPreviewUpdate()
    {
        if (!isPlaying)
            return;

        var animData = (AnimationData)target;
        var frames = animData.frames;
        if (frames == null || frames.Length == 0)
            return;

        if (Application.isPlaying)
            return; // 実行中は再生しない

        float dt = (float)EditorApplication.timeSinceStartup - previewTime;
        float fps = Mathf.Max(animData.fps, 1f);
        if (dt >= (1f / fps))
        {
            currentPreviewIndex++;
            if (currentPreviewIndex >= frames.Length)
            {
                currentPreviewIndex = animData.loop ? 0 : frames.Length - 1;
                if (!animData.loop)
                    isPlaying = false;
            }
            previewTime = (float)EditorApplication.timeSinceStartup;
            Repaint();
        }
    }

    private void OnDisable()
    {
        EditorApplication.update -= AnimationPreviewUpdate;
    }
}