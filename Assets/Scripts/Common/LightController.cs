using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
public class LightController : MonoBehaviour
{
    public float originalIntensity = 1f; // 元の光の強さ

    private Light2D light2D;
    public Light2D Light2DComponent
    {
        get { return light2D; }
    }
    private Light2DIntensityFlicker flickerEffect;

    private void Awake()
    {
        light2D = GetComponent<Light2D>();
        if (light2D == null)
        {
            Debug.LogError("Light2D component is missing on LightController.");
            return;
        }
        flickerEffect = GetComponent<Light2DIntensityFlicker>();
        if (flickerEffect != null)
        {
            originalIntensity = flickerEffect.baseIntensity;
        }
        else
        {
            //originalIntensity = light2D.intensity;
        }
    }
    public void SetIntensity(float intensity)
    {
        if (light2D != null)
        {
            light2D.intensity = intensity;
        }
    }
    public void ResetIntensity()
    {
        if (light2D != null)
        {
            light2D.intensity = originalIntensity;
        }
    }
    public void StartSmoothIntensityChange(float targetIntensity, float duration)
    {
        if (light2D != null)
        {
            StartCoroutine(SmoothIntensityChange(targetIntensity, duration));
        }
    }
    public void StartSmoothIntensityChangeDelta(float deltaIntensity, float duration)
    {
        float targetIntensity = originalIntensity + deltaIntensity;
        if (light2D != null)
        {
            StartCoroutine(SmoothIntensityChange(targetIntensity, duration));
        }
    }
    private IEnumerator SmoothIntensityChange(float targetIntensity, float duration)
    {
        float startIntensity = light2D.intensity;
        if (flickerEffect != null)
        {
            startIntensity = flickerEffect.baseIntensity;
        }
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);
            if (flickerEffect != null)
            {
                flickerEffect.baseIntensity = Mathf.Max(0f, Mathf.Lerp(startIntensity, targetIntensity, t));
            }
            else
            {
                light2D.intensity = Mathf.Max(0f, Mathf.Lerp(startIntensity, targetIntensity, t));
            }
            yield return null;
        }
        if (flickerEffect != null)
        {
            flickerEffect.baseIntensity = targetIntensity;
        }
        else
        {
            light2D.intensity = targetIntensity;
        }
    }
}