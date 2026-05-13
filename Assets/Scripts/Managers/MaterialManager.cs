using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialManager : MonoBehaviour
{
    private static MaterialManager instance;
    public static MaterialManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Object.FindAnyObjectByType<MaterialManager>();
                if (instance == null)
                {
                    GameObject obj = new GameObject("MaterialManager");
                    DontDestroyOnLoad(obj);
                    instance = obj.AddComponent<MaterialManager>();
                }
            }
            return instance;
        }

    }
    public Material defaultMaterial;
    public Material defaultUIMaterial;
    public Material GetBaseMaterial()
    {
        if (defaultMaterial == null)
        {
            Debug.LogWarning("Default material is not set in MaterialManager.");
            return null;
        }
        return defaultMaterial;
    }
    public Material GetBaseUIMaterial()
    {
        if (defaultUIMaterial == null)
        {
            Debug.LogWarning("Default UI material is not set in MaterialManager.");
            return null;
        }
        return defaultUIMaterial;
    }


}
