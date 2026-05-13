using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public Camera mainCamera; // メインカメラ
    public CameraEffects cameraEffects; // カメラエフェクト管理
    public static CameraManager Instance { get; private set; } // シングルトンインスタンス
    private void Awake()
    {
        // シングルトンの設定
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        // カメラエフェクト管理の初期化
        cameraEffects = mainCamera.GetComponent<CameraEffects>();

        // 外部から簡単に命令を出せるようにイベントを設定
        if(GlobalEventManager.Instance != null)
        {
            GlobalEventManager.Instance.OnShakeCamera += ShakeCamera;
            GlobalEventManager.Instance.OnCameraMoveToCharacter += MoveCharacterCamera;
            GlobalEventManager.Instance.OnZoomCamera += SetZoom;
        }

        if (cameraEffects == null)
        {
            Debug.LogError("CameraEffects component is missing on CameraManager.");
        }
    }
    public void MoveCharacterCamera(EntityType entityType, float speed, Vector3 offset = default(Vector3))
    {
        switch (entityType)
        {
            case EntityType.Maki:
                MoveMakiCamera(speed, offset: offset);
                break;
            case EntityType.Sae:
                MoveSaeCamera(speed, offset: offset);
                break;
            case EntityType.None:
                MoveMakiAndSaeCamera(speed, offset: offset);
                break;
        }
    }
    public void MoveToPosition(Vector2 target, float duration)
    {
        StartCoroutine(MoveCameraCoroutine(target, duration, 0f));
    }
    // 牧さんを重視してカメラを移動させる
    public void MoveMakiCamera(float speed, float cameraZoom = 0f, Vector3 offset = default(Vector3))
    {
        Transform target = PlayerManager.Instance.playerPosition;
        Vector3 targetPosition = target.position + offset;

        // カメラの移動
        StartCoroutine(MoveCameraCoroutine(targetPosition, speed, cameraZoom));
    }
    // さえさんを重視してカメラを移動させる
    public void MoveSaeCamera(float speed, float cameraZoom = 0f, Vector3 offset = default(Vector3))
    {
        Transform target = PlayerManager.Instance.narratorPosition;
        Vector3 targetPosition = target.position + offset;

        // カメラの移動
        StartCoroutine(MoveCameraCoroutine(targetPosition, speed, cameraZoom));
    }
    // 牧さんとさえさんの中心にカメラを移動させる
    public void MoveMakiAndSaeCamera(float speed, float cameraZoom = 0f, Vector3 offset = default(Vector3))
    {
        Transform maki = PlayerManager.Instance.playerPosition;
        Transform sae = PlayerManager.Instance.narratorPosition;
        Vector3 targetPosition = (maki.position + sae.position) / 2 + offset;

        // カメラの移動
        StartCoroutine(MoveCameraCoroutine(targetPosition, speed, cameraZoom));
    }
    // カメラを揺らす
    public void ShakeCamera(float duration, float power)
    {
        if (cameraEffects != null)
        {
            cameraEffects.Shake(duration, power, power);
        }
        else
        {
            Debug.LogWarning("CameraEffects is not initialized.");
        }
    }

    private IEnumerator MoveCameraCoroutine(Vector3 targetPosition, float speed, float cameraZoom)
    {
        targetPosition.z = -10; // Z軸は固定
        float elapsedTime = 0f;
        Vector3 initialPosition = cameraEffects.GetPosition();

        while (elapsedTime < speed)
        {
            cameraEffects.SetPosition(Vector3.Lerp(initialPosition, targetPosition, elapsedTime / speed));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        cameraEffects.SetPosition(targetPosition);

        // カメラのズーム
        if (cameraZoom > 0f)
        {
            cameraEffects.SetZoom(cameraZoom);
        }
        else if (cameraZoom < 0f)
        {
            cameraEffects.SetZoom(1f / Mathf.Abs(cameraZoom)); // ズームアウト
        }
    }
    public void SetZoom(float zoomLevel, float duration = 0.5f)
    {
        if (cameraEffects != null)
        {
            cameraEffects.SetZoom(zoomLevel, duration);
        }
        else
        {
            Debug.LogWarning("CameraEffects is not initialized.");
        }
    }

}
