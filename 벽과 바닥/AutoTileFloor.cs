using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class AutoTileFloor : MonoBehaviour
{
    private Renderer rend;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        // 머티리얼 인스턴스 생성 (다른 Quad랑 독립)
        rend.material = new Material(rend.sharedMaterial);
        UpdateTiling();
    }

    void UpdateTiling()
    {
        Vector3 scale = transform.localScale;

        // Quad는 XY 평면 기준 → x = 가로, y = 세로
        rend.material.mainTextureScale = new Vector2(scale.x, scale.y);
    }
}