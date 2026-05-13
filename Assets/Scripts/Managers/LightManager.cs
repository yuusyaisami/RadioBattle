using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightManager : MonoBehaviour
{
    public static LightManager Instance { get; private set; }

    private void Awake()
    {
        // シングルトンの設定
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public List<LightController> lights = new List<LightController>();
    public List<PlatformShakeVisual> platformShakes = new List<PlatformShakeVisual>();
    private void Start()
    {
        // シーン内のすべてのLightControllerを取得
        lights.AddRange(Object.FindObjectsByType<LightController>(FindObjectsInactive.Exclude));
        platformShakes.AddRange(Object.FindObjectsByType<PlatformShakeVisual>(FindObjectsInactive.Exclude));

        GlobalEventManager.Instance.OnShakeLight += ShakeLight;
        GlobalEventManager.Instance.OnDeltaLight += DeltaLight;
        GlobalEventManager.Instance.OnGlobalLightDelta += DeltaGlobalLight;

    }
    public void ShakeLight(float magnitude, float direction)
    {
        foreach (PlatformShakeVisual platformShake in platformShakes)
        {
            platformShake.AddShake(magnitude, direction);
        }
    }
    public void DeltaGlobalLight(float deltaIntensity, float duration)
    {
        foreach (LightController light in lights)
        {
            if (light.Light2DComponent.lightType == Light2D.LightType.Global)
            {
                light.StartSmoothIntensityChangeDelta(deltaIntensity, duration);
            }
        }
    }
    public void DeltaLight(float deltaIntensity, float duration)
    {
        foreach (LightController light in lights)
        {
            if (light.Light2DComponent.lightType != Light2D.LightType.Global)
                light.StartSmoothIntensityChangeDelta(deltaIntensity, duration);
        }
    }
}
