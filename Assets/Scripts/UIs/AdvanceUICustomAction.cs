using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdvanceUICustomAction : MonoBehaviour
{
    public GameObject targetObject; // 対象のGameObject
    public AdvanceUIButton advanceUIButton; // AdvanceUIButtonコンポーネント

    private void Start()
    {
        // AdvanceUIButtonのクリックイベントにカスタムアクションを追加
        if (advanceUIButton != null)
        {
            advanceUIButton.AddClickListener(OnButtonClicked);
        }
    }

    private void OnButtonClicked()
    {
        // ボタンがクリックされたときの処理
        if (targetObject != null)
        {
            // 対象のGameObjectをアクティブにする
            targetObject.SetActive(!targetObject.activeSelf);
        }
    }
}
