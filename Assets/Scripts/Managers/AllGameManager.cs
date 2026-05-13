using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
// ゲームの全体管理を行うクラス
public class AllGameManager : MonoBehaviour
{
    public static AllGameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public List<TurnDefinition> turnDataList; // ターンデータのリスト
    public List<TurnDefinition> usedTurnDataList; // 使用済みのターンデータリスト
    public TurnDefinition firstTurnDefinition; // 最初のターンデータ
    public TurnDefinition endTurnDefinition; // 最後のターンデータ
    public List<GlobalAction> initialGlobalActions; // 初期グローバルアクション

    public TurnDefinition tutorialTurnDefinition; // チュートリアル用のターンデータ

    public LightController onAirLight; // OnAir用のLight2Dオブジェクト
    public Light2D globalLight;

    public int maxTurnCount = 4; // 最大ターン数
    public int currentTurnCount = 0; // 現在のターン数

    private void Start()
    {
        // 初期化処理
        if (turnDataList.Count > 0)
        {
            
        }
        if (InputManager.isTutorial)
        {
            CameraManager.Instance.cameraEffects.FadeOut(0f); // フェードアウトを開始
            StartCoroutine(Easing.DelayFrameAction(2, () => CameraManager.Instance.cameraEffects.FadeIn(1.5f))); // フェードアウトを開始
            StartCoroutine(Easing.DelayAction(1f, () => FlowManager.Instance.StartNewDefinition(tutorialTurnDefinition)));
            globalLight.intensity = 0.8f; // グローバルライトの強度を0に設定
            PlayerAnimationManager.Instance.makiAnimation.GetComponent<Transform>().position = new Vector3(0f, -100f, 0f); // 牧さんの位置を初期化
        }
        else
        {
            GlobalEventManager.Instance.OnEndTurn += CycleTurn; // ターン終了イベントを登録
            UIManager.Instance.dialoguePanel.StartGlobalActions(initialGlobalActions);

            GlobalEventManager.Instance.OnGameEnd += EndGame; // ターン終了時に次のターンを実行
            CameraManager.Instance.cameraEffects.FadeOut(0f); // フェードアウトを開始
            UIManager.Instance.HideUI(); // UIを非表示にする
            StartCoroutine(StartNormalGameCoroutine()); // ゲーム開始時にコルーチンを開始
        }
    }
    public IEnumerator StartNormalGameCoroutine()
    {
        Light2DIntensityFlicker flicker = onAirLight.GetComponent<Light2DIntensityFlicker>();
        flicker.StopFlickering();
        flicker.Light2DComponent.intensity = 0f; // OnAirの光を消す
        yield return new WaitForSeconds(0.25f);
        CameraManager.Instance.cameraEffects.FadeIn(1f); // フェードインを開始
        flicker.StartFlickering(); // OnAirの光を点滅させる
        flicker.Light2DComponent.intensity = flicker.baseIntensity; // OnAirの光を元の強さに戻す
        yield return new WaitForSeconds(1.5f);
        yield return new WaitForSeconds(0.5f);
        UIManager.Instance.ShowUI();
        yield return new WaitForSeconds(0.3f);

        ExecuteTurn();
    }
    public void CycleTurn()
    {
        {
            ExecuteTurn();
        }
    }
    public void EndGame()
    {
        Debug.Log("ゲーム終了: 最大ターン数に達しました。");
        UIManager.Instance.resultsViewer.StartResultsView(); // 結果表示を開始
    }
    public void ExecuteTurn()
    {
        if (currentTurnCount == maxTurnCount)
        {
            currentTurnCount++; // ターン数を増やす
            FlowManager.Instance.StartNewDefinition(endTurnDefinition); // 最後のターンを開始
            return;
        }
        else if (currentTurnCount > maxTurnCount)
        {
            // 完全終了
            return;
        }
        if (currentTurnCount == 0)
        {
            currentTurnCount++; // 最初のターンはカウントアップ
            TurnDefinition firstTurnData = firstTurnDefinition; // 最初のターンデータを選択
            FlowManager.Instance.StartNewDefinition(firstTurnData);
        }
        else if (turnDataList.Count > 0)
        {
            TurnDefinition currentTurnData = SelectTurnDefinition(turnDataList); // ターンデータを選択
            if (currentTurnData == null) return; // ターンデータがない場合は終了
            currentTurnCount++; // 現在のターン数を増やす
            FlowManager.Instance.StartNewDefinition(currentTurnData); // ターンを開始
            usedTurnDataList.Add(currentTurnData); // 使用済みリストに追加
            turnDataList.Remove(currentTurnData); // ターンデータリストから削除
        }
    }
    public TurnDefinition SelectTurnDefinition(List<TurnDefinition> turnDataList)
    {
        if (turnDataList.Count == 0)
        {
            Debug.LogWarning("No turn data available to select.");
            return null; // ターンデータがない場合はnullを返す
        }
        float totalFrequency = 0f;
        foreach (var turnData in turnDataList)
        {
            totalFrequency += turnData.frequency; // 全ての頻度を合計
        }
        float randomValue = Random.Range(0f, totalFrequency); // ランダムな値を生成
        float cumulativeFrequency = 0f;
        foreach (var turnData in turnDataList)
        {
            cumulativeFrequency += turnData.frequency;
            if (cumulativeFrequency >= randomValue)
            {
                return turnData; // 選択されたターンデータを返す
            }
        }
        return null; // ここに到達することはないはず
    }

}
