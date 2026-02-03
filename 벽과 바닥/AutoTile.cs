using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class AutoTile : MonoBehaviour
{
    private Renderer rend;

    void Awake()
    {
        rend = GetComponent<Renderer>();

        // 실행 시점에만 인스턴스화 (Prefab 원본 건드리지 않음)
        rend.material = new Material(rend.sharedMaterial);

        UpdateTiling();
    }

    void UpdateTiling()
    {
        Vector3 scale = transform.localScale;
        Vector3 pos = transform.position;

        // 크기에 따라 타일 개수 조절
        float tileX = scale.z; // Z 방향
        float tileY = scale.y; // Y 방향

        // 타일 크기 적용
        rend.material.mainTextureScale = new Vector2(tileX, tileY);

        // Y 좌표 기준으로 Offset 조절 (1 단위마다 패턴 반복)
        rend.material.mainTextureOffset = new Vector2(0, pos.y % 1f);
    }
}
