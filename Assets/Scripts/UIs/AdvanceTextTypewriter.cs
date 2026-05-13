using System;
using System.Collections;
using TMPro;
using UnityEngine;
public enum TextPositionType
{
    None,
    Center
}
[RequireComponent(typeof(TextMeshProUGUI))]
public class AdvanceTextTypewriter : AdvanceText
{
    [Header("タイピング設定")]
    public float letterDelay = 0.05f;
    public Vector3 appearOffset = new Vector3(0, -30f, 0);
    public float animationDuration = 0.3f;

    private TextMeshProUGUI _tmp => textMeshPro;
    private Coroutine _typeRoutine;
    private Coroutine[] _letterRoutines;
    private Vector3[] _offsets;
    private int _totalChars;
    private Action _onComplete;
    public void Start()
    {
        Init();
        fontSize = _tmp.fontSize;

    }
    public void SelfInit()
    {
        _tmp.text = "";
        _tmp.ForceMeshUpdate();
        _totalChars = 0;
        InitializeOffsets(_totalChars, fullImmediate: true);
        _tmp.maxVisibleCharacters = 0;
        _onComplete = null; // 完了コール
    }
    public void ResetText()
    {
        SelfInit();
    }
    public void ResetCoroutines()
    {
        _onComplete = null; // 完了コール
    }

    /// <summary>
    /// 通常のタイプライター再生（全文打ち込み）
    /// </summary>
    public void SetText(string text, Action onComplete = null)
    {
        //if (gameObject.activeInHierarchy == false) return;
        InitializeForNewText(text, 0);
        _onComplete = onComplete;
        _typeRoutine = StartCoroutine(TypewriterCoroutine(0));
    }
    public void SetTextInAction(string text,Action onComplete, Action onViewText = null, int index = 0)
    {
        InitializeForNewText(text, 0);
        _onComplete = onComplete;
        if(_typeRoutine != null) StopCoroutine(_typeRoutine);
        _typeRoutine = StartCoroutine(TypewriterCoroutine(0, onViewText));
    }

    /// <summary>
    /// アニメーションをせずに即座にテキストを置き換える
    /// </summary>
    public void SetTextImmediate(string text)
    {
        StopAllTyping();
        _tmp.text = text;
        _tmp.ForceMeshUpdate();
        _onComplete = null; // 完了コール
        InitializeOffsets(text.Length, fullImmediate: true);
        _tmp.maxVisibleCharacters = text.Length;
    }

    /// <summary>
    /// 現在のテキストと newText を比較し、共通部分は残して、
    /// 足りない部分だけをタイプライター風に挿入する
    /// </summary>
    public void AnimateToText(string newText, Action onComplete = null)
    {
        // 停止＆現在のフルテキストを取得
        StopAllTyping();
        _tmp.ForceMeshUpdate();
        string old = _tmp.text ?? "";

        // プレフィックス長を計算
        int prefix = 0;
        int max = Mathf.Min(old.Length, newText.Length);
        while (prefix < max && old[prefix] == newText[prefix]) prefix++;

        // 新しいテキストを設定し、タイプ開始位置を prefix に
        InitializeForNewText(newText, prefix);
        _onComplete = onComplete;
        _typeRoutine = StartCoroutine(TypewriterCoroutine(prefix));
    }

    // コルーチン／ルーチンをすべて停止し、配列クリア
    private void StopAllTyping()
    {
        if (_typeRoutine != null) { StopCoroutine(_typeRoutine); _typeRoutine = null; }
        if (_letterRoutines != null)
            foreach (var r in _letterRoutines) if (r != null) StopCoroutine(r);
    }

    // 新しいテキストに切り替え後の初期化
    private void InitializeForNewText(string text, int visibleCount)
    {
        _tmp.text = text;
        _tmp.ForceMeshUpdate();
        _totalChars = _tmp.textInfo.characterCount;
        InitializeOffsets(_totalChars, fullImmediate: false);

        _letterRoutines = new Coroutine[_totalChars];
        _tmp.maxVisibleCharacters = visibleCount;
        ApplyOffsets();  // プレフィックスは offset=0、それ以外に appearOffset
    }

    // オフセット配列を作り直す
    private void InitializeOffsets(int count, bool fullImmediate)
    {
        _offsets = new Vector3[count];
        for (int i = 0; i < count; i++)
            _offsets[i] = fullImmediate ? Vector3.zero : appearOffset;
    }

    // タイプライター本体
    private IEnumerator TypewriterCoroutine(int startIndex, Action onViewText = null)
    {
        for (int i = startIndex; i < _totalChars; i++)
        {
            _tmp.maxVisibleCharacters = i + 1;
            _letterRoutines[i] = StartCoroutine(LetterAppearAnimation(i));
            if (onViewText != null)
            {
                onViewText.Invoke();
            }
            yield return new WaitForSeconds(letterDelay);
        }
        _typeRoutine = null;
        _onComplete?.Invoke(); // 完了コール
        _onComplete = null;
    }

    // １文字ずつ落ちてくるアニメ
    private IEnumerator LetterAppearAnimation(int index)
    {
        if (_offsets == null || index >= _offsets.Length)
        {
            Debug.LogWarning($"[Typewriter] Invalid offset index: {index}, offsets length: {_offsets?.Length ?? 0}");
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / animationDuration);
            float eased = Easing.EaseOutBack(t);
            if (_offsets == null || index >= _offsets.Length)
            {
                //Debug.LogWarning($"[Typewriter] Invalid offset index: {index}, offsets length: {_offsets?.Length ?? 0}");
                continue;
            }
            _offsets[index] = Vector3.LerpUnclamped(appearOffset, Vector3.zero, eased);
            ApplyOffsets();
            yield return null;
        }
        if (_offsets != null && index < _offsets.Length)
        {
            //Debug.LogWarning($"[Typewriter] Invalid offset index: {index}, offsets length: {_offsets?.Length ?? 0}");
            _offsets[index] = Vector3.zero;
        }
        ApplyOffsets();
        if (_letterRoutines != null && index < _letterRoutines.Length)
            _letterRoutines[index] = null;
    }


    // 頂点オフセットをまとめて適用
    private void ApplyOffsets()
    {
        _tmp.ForceMeshUpdate();
        var info = _tmp.textInfo;
        for (int i = 0; i < info.characterCount; i++)
        {
            var ci = info.characterInfo[i];
            if (!ci.isVisible) continue;

            int mat = ci.materialReferenceIndex;
            int vert = ci.vertexIndex;
            var verts = info.meshInfo[mat].vertices;
            Vector3 off = _offsets[i];

            verts[vert + 0] += off;
            verts[vert + 1] += off;
            verts[vert + 2] += off;
            verts[vert + 3] += off;
        }
        _tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
    }
    // 例：SetTextから直接呼ぶ場合は、コルーチン経由で1フレーム待機してからInitializeForNewTextを呼ぶ
    IEnumerator DelayedInit(string text, int visibleCount)
    {
        yield return null;
        InitializeForNewText(text, visibleCount);
    }

}
