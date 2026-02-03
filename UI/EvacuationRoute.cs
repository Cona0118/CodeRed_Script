using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class IntIntPair
{
    public int key;
    public int value;
}

public class EvacuationRoute : MonoBehaviour
{
    [Header("UITimer 참조")]
    public UITimer uiTimer;

    [Header("경로 지점")]
    public List<Transform> routePoints;

    [Header("Line 프리팹 (Collider 없는 큐브)")]
    public GameObject lineSegmentPrefab;

    [Header("플레이어")]
    public Transform player;

    [Header("업데이트 간격 (초)")]
    public float updateInterval = 5f;

    public float updateTimer = 0f;

    [Header("Inspector에서 수정할 수 있는 리스트")]
    public List<IntIntPair> routeList = new List<IntIntPair>();

    private Dictionary<int, int> routeMap;

    void Awake()
    {
        routeMap = new Dictionary<int, int>();
        foreach (var pair in routeList)
        {
            if (!routeMap.ContainsKey(pair.key))
            {
                routeMap.Add(pair.key, pair.value);
            }
        }
    }

    void Update()
    {
        updateTimer += Time.deltaTime;

        if(uiTimer.elapsedTime >= uiTimer.Second_Trumpet)
        {
            if (updateTimer >= updateInterval)
            {
                updateTimer = 0f;
                DrawRouteFromClosestPoint();
            }
        }
    }

    void DrawRouteFromClosestPoint()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        int startIndex = GetNearestPointIndex(player.position);
        Debug.Log($"[Evacuation] Closest Start Index: {startIndex}");

        if (startIndex == -1)
        {
            Debug.LogWarning("No nearest point found!");
            return;
        }

        while (routeMap.ContainsKey(startIndex))
        {
            int targetIndex = routeMap[startIndex];

            if (!IsValidIndex(startIndex) || !IsValidIndex(targetIndex))
            {
                Debug.LogWarning($"Invalid index: {startIndex} → {targetIndex}");
                break;
            }

            Debug.Log($"Draw Segment: {startIndex} → {targetIndex}");

            CreateLineSegment(routePoints[startIndex], routePoints[targetIndex]);

            if (targetIndex == 0) break;
            startIndex = targetIndex;
        }
    }

    int GetNearestPointIndex(Vector3 position)
    {
        float minDist = float.MaxValue;
        int nearestIndex = -1;

        for (int i = 0; i < routePoints.Count; i++)
        {
            if (routePoints[i] == null)
            {
                Debug.LogWarning($"routePoints[{i}] is null");
                continue;
            }

            float dist = Vector3.Distance(position, routePoints[i].position);
            Debug.Log($"Index {i}, Dist: {dist}");

            if (dist < minDist)
            {
                minDist = dist;
                nearestIndex = i;
            }
        }

        Debug.Log($"Nearest Index: {nearestIndex}, MinDist: {minDist}");
        return nearestIndex;
    }

    void CreateLineSegment(Transform from, Transform to)
    {
        Vector3 start = from.position;
        Vector3 end = to.position;
        Vector3 dir = end - start;
        float dist = dir.magnitude;
        Vector3 mid = start + dir / 2f;

        GameObject segment = Instantiate(lineSegmentPrefab, mid, Quaternion.LookRotation(dir), transform);
        segment.transform.localScale = new Vector3(0.1f, 0.1f, dist); // 두께는 필요 시 조정
    }

    bool IsValidIndex(int index)
    {
        return index >= 0 && index < routePoints.Count;
    }
}
