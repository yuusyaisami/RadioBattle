using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Light2DのIntensityを時間経過やノイズで動的に揺らす
/// </summary>
[RequireComponent(typeof(Light2D))]
public class Light2DIntensityFlicker : MonoBehaviour
{
    public float baseIntensity = 1f;         // 平均値
    public float amplitude = 0.3f;           // 最大変動幅
    public float speed = 2f;                 // サイン波の速さ
    public float noiseStrength = 0.1f;       // ノイズ強度
    public float noiseSpeed = 1f;            // ノイズ変化の速さ

    private Light2D light2d;
    public Light2D Light2DComponent { get { return light2d; } }
    private float seed;
    private bool isFlickering = true;

    void Awake()
    {
        light2d = GetComponent<Light2D>();
        seed = Random.value * 1000f;
    }
    public void StartFlickering()
    {
        isFlickering = true;
    }
    public void StopFlickering()
    {
        isFlickering = false;
        light2d.intensity = baseIntensity;
    }
    void Update()
    {
        if (!isFlickering) return;

        float time = Time.time;
        // サイン波成分
        float flicker = Mathf.Sin(time * speed) * amplitude;
        // ノイズ成分
        float noise = (Mathf.PerlinNoise(seed, time * noiseSpeed) - 0.5f) * 2f * noiseStrength;

        // Intensityを合成してセット
        light2d.intensity = Mathf.Max(0, baseIntensity + flicker + noise);
    }
}
