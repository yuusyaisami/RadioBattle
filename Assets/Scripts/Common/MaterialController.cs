using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public enum BlendColorType
{
    None = 0, // ブレンドなし
    Overlay = 1, // オーバーレイ
    Multiply = 2, // 乗算ブレンド
    Add = 3, // 加算ブレンド
    Hue = 4, // 色相ブレンド
    CenterSelective = 5 // センター選択的ブレンド(0.5を中心にブレンド)
}
public class MaterialController : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Image imageRenderer; // UI用のImageコンポーネント
    private Material material;
    private float flashAmount = 0f; // フラッシュの強度

    private Coroutine flashCoroutine;

    public BlendColorType initBlendColorType = BlendColorType.None;
    public Color initBlendColor = Color.white;


    private void Start()
    {

        // SpriteRendererが存在する場合、マテリアルを設定
        SetupSpriteMaterial();
        // Imageコンポーネントが存在する場合、マテリアルを設定
        SetupUIImageMaterial();
        if(initBlendColorType > BlendColorType.None && initBlendColorType <= BlendColorType.CenterSelective)
            SetBlendMode(initBlendColorType, initBlendColor);
    }


    public void SetMaterial(Material newMaterial)
    {
        if (spriteRenderer != null && newMaterial != null)
        {
            spriteRenderer.material = newMaterial;
            material = newMaterial;
        }
    }
    public void SetBlendMode(BlendColorType blendMode, Color blendColor)
    {
        if (material == null)
        {
            SetupUIImageMaterial();
            SetupSpriteMaterial();
        }
        if (material == null)
        {
            Debug.LogError("Material is still null after setup, cannot set blend mode.");
            return;
        }

        material.SetFloat("_BlendMode", (float)blendMode);
        material.SetColor("_BlendColor", blendColor);
    }
    public void SetFlash(float amount, bool isForce = false)
    {
        if (material == null)
        {
            SetupUIImageMaterial();
            SetupSpriteMaterial();
        }
        if (material != null)
        {
            if (isForce && flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine); // 既存のフラッシュを停止
                flashCoroutine = null; // コルーチンをリセット
            }
            if (flashCoroutine == null)
                material.SetFloat("_FlashAmount", flashAmount = amount);
        }
    }
    public void StartFlash(float duration, float interval)
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine); // 既存のフラッシュを停止
        }
        flashCoroutine = StartCoroutine(Flash(duration, interval));
    }
    // フラッシュの点滅
    public IEnumerator Flash(float duration, float interval)
    {
        if (material == null) yield break;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            material.SetFloat("_FlashAmount", 0.5f); // フラッシュを強くする
            yield return new WaitForSeconds(interval);
            material.SetFloat("_FlashAmount", 0.2f); // フラッシュを元に戻す
            yield return new WaitForSeconds(interval);
            elapsed += interval * 2; // 2回の待機時間を加算
        }
        material.SetFloat("_FlashAmount", 0f); // フラッシュを完全にオフにする
        flashCoroutine = null; // コルーチンをリセット
    }
private void SetupUIImageMaterial()
{
    imageRenderer = GetComponent<Image>();
    if (imageRenderer != null)
        {
            var mat = imageRenderer.material;
            if (mat == null)
            {
                Debug.LogWarning("imageRenderer.material is null, creating new material.");
                // デフォルトのシェーダーでMaterialを作成
                Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
                if (shader != null)
                {
                    mat = new Material(shader);
                    imageRenderer.material = mat;
                    material = mat;
                    Debug.Log("[SetupUIImageMaterial] Created and assigned new material.");
                }
                else
                {
                    Debug.LogError("Could not find URP/2D/Sprite-Lit-Default shader.");
                    material = null;
                }
            }
            else if (mat.shader.name == "Universal Render Pipeline/2D/Sprite-Lit-Default")
            {
                Material baseMat = MaterialManager.Instance.GetBaseUIMaterial();
                if (baseMat != null)
                {
                    Material instMat = new Material(baseMat);
                    imageRenderer.material = instMat;
                    material = instMat;
                }
                else
                {
                    Debug.LogWarning("[Start] BaseMaterialがnullです");
                    material = null;
                }
            }
            else
            {
                Material instMat = new Material(mat);
                imageRenderer.material = instMat;
                material = instMat;
            }
        }
        else
        {
            Debug.LogWarning("imageRenderer is null");
            material = null;
        }


    }
    private void SetupSpriteMaterial()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            var mat = spriteRenderer.sharedMaterial;
            if (mat != null && mat.shader.name == "Universal Render Pipeline/2D/Sprite-Lit-Default")
            {
                Material baseMat = MaterialManager.Instance.GetBaseMaterial();
                if (baseMat != null)
                {
                    Material instMat = new Material(baseMat);
                    spriteRenderer.material = instMat;
                    material = instMat;
                }
                else
                {
                    Debug.LogWarning("[Start] BaseMaterialがnullです");
                    material = null;
                }
            }
            else if (mat != null)
            {
                Material instMat = new Material(mat);
                spriteRenderer.material = instMat;
                material = instMat;
            }
        }
    }
}
