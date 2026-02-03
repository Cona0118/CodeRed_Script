using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// 셀의 재질 종류 정의
public enum FieldMaterial
{
    Wood,
    Marvel,
    AntiFire
}

public class GridFireField : MonoBehaviour
{
    // 필드 설정
    public int width = 26;
    public int height = 30;
    public float cellSize = 0.5f;
    public LayerMask floorLayer;
    public LayerMask wallLayer;

    public FireCell[,] grid;

    [Header("최초 점화")]
    public Transform firstFirePoint;

    [Header("불 프리팹")]
    public GameObject firePrefab;
    public Transform Fireparent;

    [Tooltip("불 퍼짐 간격 (초 단위)")]
    public float spreadDelay = 0.5f;

    private bool fireUnlocked = false;
    public UITimer uiTimer;

    [Header("필드 확률 변수")]
    public int Wood;
    public int Marvel;
    public int AntiFire;
    public int none;

    [Header("연기 옵션")]
    public float SmokePos_Y = 1.75f;
    public Transform Smokeparent;
    public GameObject SmokePrefab;
    public float smokeSpreadDelay = 1.0f;  // 연기 확산 지연 시간 (초)

    public float SmokeRatio { get; private set; } = 0f;

    private List<Vector2Int> fireFront = new List<Vector2Int>();


    void Start()
    {
        InitializeGrid(); // 그리드 초기화
    }

    void Update()
    {
        // 타이머 시작 후 지정 시간 지나면 불 확산 시작
        if (uiTimer == null) return;

        if (!fireUnlocked && uiTimer.elapsedTime >= uiTimer.First_Trumpet)
        {
            fireUnlocked = true;
            EnableSpreadAllCells();     // 모든 셀에 canSpread 활성화
            StartFirstFire();           // 최초 점화
            StartCoroutine(SpreadFireLoop()); // 불 확산 시작
        }
    }

    void InitializeGrid()
    {
        grid = new FireCell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // 레이캐스트로 바닥 탐지
                Vector3 rayOrigin = new Vector3(x * cellSize, 1.0f, y * cellSize) - new Vector3(cellSize / 2f, 0, cellSize / 2f);
                if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 5f, floorLayer))
                {
                    FieldMaterial material = FieldMaterial.Wood;

                    if (hit.collider.CompareTag("Marvel")) material = FieldMaterial.Marvel;
                    else if (hit.collider.CompareTag("Wood")) material = FieldMaterial.Wood;

                    grid[x, y] = new FireCell
                    {
                        isFire = false,
                        canSpread = false,
                        material = material,
                        position = new Vector2Int(x, y)
                    };
                }
                else
                {
                    grid[x, y] = null;
                }
            }
        }

        // 생성된 셀 수 디버그 출력
        int count = 0;
        foreach (var cell in grid)
        {
            if (cell != null) count++;
        }
    }

    void StartFirstFire()
    {
        if (firstFirePoint == null) return;

        Vector3 pos = firstFirePoint.position;
        int x = Mathf.RoundToInt(pos.x / cellSize);
        int y = Mathf.RoundToInt(pos.z / cellSize);

        if (InBounds(x, y) && grid[x, y] != null)
        {
            Vector2Int firstpos = new Vector2Int(x, y);
            if (!fireFront.Contains(firstpos))
                fireFront.Add(firstpos);

            IgniteCell(x, y);        // 불 점화
            StartCoroutine(SpreadSmokeLoop(firstpos));  // 최초 연기 셀 시작
        }
    }

    IEnumerator SpreadSmokeLoop(Vector2Int start)
    {
        Queue<Vector2Int> smokeQueue = new Queue<Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

        smokeQueue.Enqueue(start);
        visited.Add(start);

        while (smokeQueue.Count > 0)
        {
            Vector2Int pos = smokeQueue.Dequeue();
            FireCell cell = grid[pos.x, pos.y];

            // 연기 안 퍼졌으면 퍼트림
            if (!cell.isSmoke)
            {
                SpawnSmokeAt(pos.x, pos.y);
                cell.isSmoke = true;
            }

            yield return new WaitForSeconds(smokeSpreadDelay); // n초 대기 후 확산

            foreach (var offset in new Vector2Int[] {
            new Vector2Int(2, 0), new Vector2Int(-2, 0),
            new Vector2Int(0, 2), new Vector2Int(0, -2)
        })
            {
                Vector2Int next = pos + offset;
                if (!InBounds(next.x, next.y)) continue;

                FireCell nextCell = grid[next.x, next.y];
                if (nextCell == null || nextCell.isSmoke) continue;

                // 벽으로 막혀 있으면 연기 확산 안 됨
                Vector3 from = GridToWorld(pos);
                Vector3 to = GridToWorld(next);
                Vector3 dir = (to - from).normalized;
                float dist = Vector3.Distance(from, to);
                if (Physics.Raycast(from + Vector3.up * 0.5f, dir, dist, wallLayer))
                    continue;

                // 큐에 추가
                smokeQueue.Enqueue(next);
                visited.Add(next);
            }
        }
    }

    void SpawnSmokeAt(int x, int y)
    {
        Vector3 worldPos = new Vector3(x * cellSize, SmokePos_Y, y * cellSize); // 천장 쪽 위치
        GameObject smoke = Instantiate(SmokePrefab, worldPos, Quaternion.identity, Smokeparent);
        smoke.transform.localScale = Vector3.one; // 필요시 조절
    }

    void IgniteCell(int x, int y)
    {
        FireCell cell = grid[x, y];
        if (cell == null || cell.isFire || cell.isExtinguished) return;

        cell.isFire = true;
        cell.canSpread = true;

        // 월드 위치에 불 프리팹 생성
        Vector3 worldPos = new Vector3(x * cellSize, 0f, y * cellSize) - new Vector3(cellSize / 2f, 0, cellSize / 2f);
        GameObject fireObj = Instantiate(firePrefab, worldPos + Vector3.up * 0.05f, Quaternion.identity, Fireparent);
        fireObj.transform.localScale = new Vector3(0.25f, 0.1f, 0.25f);

        Vector2Int pos = new Vector2Int(x, y);
        if (!fireFront.Contains(pos))
            fireFront.Add(pos);
    }

    void EnableSpreadAllCells()
    {
        // 모든 셀의 canSpread = true
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var cell = grid[x, y];
                if (cell != null) cell.canSpread = true;
            }
        }
    }

    IEnumerator SpreadFireLoop()
    {
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

        // 최초 불이 붙은 셀을 queue에 추가
        foreach (var pos in fireFront)
        {
            queue.Enqueue(pos);
            visited.Add(pos);
        }

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            yield return new WaitForSeconds(spreadDelay); // 퍼짐 간격 대기

            foreach (var offset in new Vector2Int[]
            {
            new Vector2Int(1, 0), new Vector2Int(-1, 0),
            new Vector2Int(0, 1), new Vector2Int(0, -1)
            })
            {
                Vector2Int next = current + offset;

                if (!InBounds(next.x, next.y)) continue;

                FireCell target = grid[next.x, next.y];

                // 조건 필터
                if (target == null || target.isFire || !target.canSpread || target.isExtinguished)
                {
                    continue;
                }

                // 벽 충돌 체크
                Vector3 from = GridToWorld(current);
                Vector3 to = GridToWorld(next);
                Vector3 dir = (to - from).normalized;
                float dist = Vector3.Distance(from, to);

                if (Physics.Raycast(from + Vector3.up * 0.5f, dir, dist, wallLayer))
                {
                    continue;
                }

                int threshold = target.material switch
                {
                    FieldMaterial.Wood => Wood,
                    FieldMaterial.Marvel => Marvel,
                    FieldMaterial.AntiFire => AntiFire,
                    _ => none
                };

                int rand = Random.Range(0, 300);

                if (rand >= threshold)
                {
                    IgniteCell(next.x, next.y);

                    if (!visited.Contains(next))
                    {
                        queue.Enqueue(next);
                        visited.Add(next);
                    }
                }
                else
                {
                    // 확산 실패했지만 방문 안 했으면 재시도 위해 큐에 넣음
                    if (!visited.Contains(next))
                    {
                        queue.Enqueue(next);
                        visited.Add(next); // 단, 중복 안 되게 주의
                    }
                }
            }
        }
    }

    void TryStartFireCoroutine(Vector2Int pos)
    {
        FireCell cell = grid[pos.x, pos.y];
        if (cell.fireRoutine == null)
        {
            cell.fireRoutine = StartCoroutine(FireAttemptRoutine(pos));
        }
    }

    IEnumerator FireAttemptRoutine(Vector2Int pos)
    {
        FireCell cell = grid[pos.x, pos.y];

        while (!cell.isFire)
        {
            // 확산 시도 로그

            // 주변 벽 체크 등 조건 검사 생략 가능 (혹은 추가해도 됨)
            int threshold = cell.material switch
            {
                FieldMaterial.Wood => Wood,
                FieldMaterial.Marvel => Marvel,
                FieldMaterial.AntiFire => AntiFire,
                _ => none
            };

            int rand = Random.Range(0, 300);
            if (rand >= threshold)
            {
                IgniteCell(pos.x, pos.y);

                // 주변 네 방향에 대해 재귀적으로 시도
                foreach (var offset in new Vector2Int[]
                {
                new Vector2Int(1, 0), new Vector2Int(-1, 0),
                new Vector2Int(0, 1), new Vector2Int(0, -1)
                })
                {
                    Vector2Int next = pos + offset;
                    if (!InBounds(next.x, next.y)) continue;

                    FireCell nextCell = grid[next.x, next.y];
                    if (nextCell == null || nextCell.isFire || !nextCell.canSpread) continue;

                    TryStartFireCoroutine(next);
                }

                yield break; // 불 붙었으면 종료
            }

            yield return new WaitForSeconds(spreadDelay);
        }
    }

    Vector3 GridToWorld(Vector2Int pos)
    {
        float cs = cellSize;
        return new Vector3(pos.x * cs, 0f, pos.y * cs) - new Vector3(cs / 2f, 0, cs / 2f);
    }

    void OnDrawGizmos()
    {
        if (grid == null) return;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var cell = grid[x, y];
                if (cell == null) continue;

                Vector3 pos = new Vector3(x * cellSize, 0f, y * cellSize) - new Vector3(cellSize / 2f, 0, cellSize / 2f);

                // 셀 상태에 따라 색상 결정
                if (cell.isFire) Gizmos.color = Color.red;
                else if (!cell.canSpread) Gizmos.color = Color.gray;
                else if (cell.isExtinguished) Gizmos.color = Color.blue;
                else Gizmos.color = Color.green;

                Gizmos.DrawCube(pos + Vector3.up * 0.01f, Vector3.one * cellSize * 0.9f);
            }
        }
    }

    public bool InBounds(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    // 1. 런타임 시각화 온오프 플래그와 재질
    [SerializeField] private bool runtimeGizmoOn = false;
    private static Material runtimeMat;

    // 2. Alpha0 키로 토글. 기존 Update는 수정하지 않고 LateUpdate에서 처리
    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Alpha0))
            runtimeGizmoOn = !runtimeGizmoOn;
    }

    // 3. 런타임 그리드 렌더용 머티리얼 준비
    void EnsureRuntimeMaterial()
    {
        if (runtimeMat != null) return;
        var shader = Shader.Find("Hidden/Internal-Colored");
        runtimeMat = new Material(shader)
        {
            hideFlags = HideFlags.HideAndDontSave
        };
        runtimeMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        runtimeMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        runtimeMat.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
        runtimeMat.SetInt("_ZWrite", 0);
    }

    // 4. 셀 상태에 따라 색상 반환. Gizmos 로직과 동일한 기준
    Color GetCellColor(FireCell cell)
    {
        if (cell == null) return new Color(0, 0, 0, 0);
        if (cell.isFire) return Color.red;
        else if (!cell.canSpread) return Color.gray;
        else if (cell.isExtinguished) return Color.blue;
        else return Color.green;
    }

    // 5. 게임 뷰에서 러ntime 시각화 그리기
    void OnRenderObject()
    {
        if (!runtimeGizmoOn) return;
        if (grid == null) return;

        EnsureRuntimeMaterial();
        runtimeMat.SetPass(0);

        GL.PushMatrix();
        GL.Begin(GL.TRIANGLES); // 사각형을 두 개의 삼각형으로 그림

        float shrink = cellSize * 0.9f;      // Gizmos와 유사한 여백
        float half = shrink * 0.5f;
        float y = 0.01f;                      // 지면 위 살짝 띄우기

        for (int x = 0; x < width; x++)
        {
            for (int yIdx = 0; yIdx < height; yIdx++)
            {
                var cell = grid[x, yIdx];
                if (cell == null) continue;

                // 셀 중심 좌표
                float cx = x * cellSize - cellSize * 0.5f;
                float cz = yIdx * cellSize - cellSize * 0.5f;

                // 색 설정
                Color c = GetCellColor(cell);
                GL.Color(new Color(c.r, c.g, c.b, 0.6f));

                // 꼭짓점
                Vector3 v0 = new Vector3(cx - half, y, cz - half);
                Vector3 v1 = new Vector3(cx + half, y, cz - half);
                Vector3 v2 = new Vector3(cx + half, y, cz + half);
                Vector3 v3 = new Vector3(cx - half, y, cz + half);

                // 두 개의 삼각형으로 채움
                // v0, v1, v2
                GL.Vertex(v0);
                GL.Vertex(v1);
                GL.Vertex(v2);
                // v0, v2, v3
                GL.Vertex(v0);
                GL.Vertex(v2);
                GL.Vertex(v3);
            }
        }

        GL.End();
        GL.PopMatrix();
    }
}

// 셀의 속성 정의
public class FireCell
{
    public bool isFire;
    public bool canSpread;
    public FieldMaterial material;
    public Vector2Int position;
    public bool isExtinguished = false;
    public bool isBurned = false;
    public bool isSmoke = false;

    public Coroutine fireRoutine = null;
}