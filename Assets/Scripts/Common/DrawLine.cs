using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawLine : MonoBehaviour
{
    public Vector2 fromPosition;
    public Vector2 toPosition;
    public Vector2 offset = Vector2.zero; // オフセットを追加
    public bool isMeToPosition = true;
    [Range(1, 16)] public int width = 1;      // 幅はintが自然
    public Color color = Color.white;
    private List<GameObject> pixelPool = new List<GameObject>();
    public GameObject pixelPrefab; // 1px SpriteRenderer付きPrefab

    private void Awake()
    {
        toPosition = isMeToPosition ? (Vector2)transform.position : Vector2.zero;
    }

    private void Update()
    {
        if (isMeToPosition)
            toPosition = (Vector2)transform.position;
        DrawPixelLine(fromPosition, toPosition, width);
    }

    void EnsurePool(int requiredCount)
    {
        while (pixelPool.Count < requiredCount)
        {
            var go = Instantiate(pixelPrefab, this.transform);
            go.SetActive(false);
            pixelPool.Add(go);
        }
    }

    public void DrawPixelLine(Vector2 from, Vector2 to, int width = 1)
    {
        // 線分方向（from→to）で、ピクセル座標列
        List<Vector2> mainPositions = new List<Vector2>();
        int x0 = Mathf.RoundToInt(from.x * 16f);
        int y0 = Mathf.RoundToInt(from.y * 16f);
        int x1 = Mathf.RoundToInt(to.x * 16f);
        int y1 = Mathf.RoundToInt(to.y * 16f);
        int dx = Mathf.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
        int dy = -Mathf.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
        int err = dx + dy, e2;
        while (true)
        {
            mainPositions.Add(new Vector2(x0, y0));
            if (x0 == x1 && y0 == y1) break;
            e2 = 2 * err;
            if (e2 >= dy) { err += dy; x0 += sx; }
            if (e2 <= dx) { err += dx; y0 += sy; }
        }

        // 幅分だけ周囲に展開
        HashSet<Vector2> allPositions = new HashSet<Vector2>();
        // 線の法線（垂直方向）を算出
        Vector2 dir = (to - from).normalized;
        Vector2 normal = new Vector2(-dir.y, dir.x); // 正規直交ベクトル

        for (int i = 0; i < mainPositions.Count; i++)
        {
            Vector2 basePos = mainPositions[i];

            for (int w = -(width / 2); w <= (width - 1) / 2; w++)
            {
                // 幅方向にずらす
                float offsetX = normal.x * w;
                float offsetY = normal.y * w;

                // ピクセル座標系に変換して整数化
                int px = Mathf.RoundToInt(basePos.x + offsetX);
                int py = Mathf.RoundToInt(basePos.y + offsetY);

                allPositions.Add(new Vector2(px, py));
            }
        }

        // 必要なプール数を確保
        EnsurePool(allPositions.Count);

        int idx = 0;
        foreach (var pos in allPositions)
        {
            var pixel = pixelPool[idx++];
            pixel.transform.position = new Vector3(pos.x / 16f + offset.x, pos.y / 16f + offset.y, 0f);
            pixel.SetActive(true);

            var sr = pixel.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = color;
        }
        // 余った分は非表示
        for (int i = idx; i < pixelPool.Count; i++)
            pixelPool[i].SetActive(false);
    }
}
