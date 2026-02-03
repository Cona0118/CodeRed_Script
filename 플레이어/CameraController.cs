using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using DoorScript;

public enum FireType
{
    A,
    C,
    K,
    Subway,
    Building_1,
    Building_2
}

public class CameraController : MonoBehaviour
{
    #region 변수
    [Header("플레이어 및 카메라")]
    public GameObject player;                        // 따라갈 플레이어
    public Vector3 cameraOffset = new Vector3(0, 0.35f, 0); // 플레이어 머리 위치
    public float sensitivity = 2f;                  // 마우스 감도
    public Vector2 pitchLimits = new Vector2(-60f, 60f); // 상하 회전 제한
    public float yaw = 0f;                          // 좌우 회전 각도
    public float pitch = 0f;                        // 상하 회전 각도

    [Header("클리어 이미지")]
    public Image ClearImage;

    [Header("아이템")]
    public Transform itemPlaer;
    public GameObject EquipUI;
    public GameObject Equip_Info;
    public Text EquipUI_Info;
    public GameObject HoldingUI;
    public GameObject Hover_Name;
    public Text EquipUI_Name_Text;
    public string EquipItemName;
    public GameObject ControlUI;

    [Header("소화기")]
    public GameObject fireExParticle;    // 소화 파티클 시작 위치
    public float extinguishRadius = 1.2f;   // 소화 반경
    public bool spraying = false;
    public bool doOnlyOnce = false;

    [Header("들고있는 아이템")]
    public GameObject heldingItem;    // 들고 있는 소화기

    [Header("상호작용 대화문")]
    public GameObject interaction_1;
    public GameObject interaction_2;
    public GameObject interaction_3;
    public Text interactionQuestion;
    public Text interactionAnswer_1;
    public Text interactionAnswer_2;
    public bool isIt = true;

    [Header("힌트")]
    public GameObject HintUI;
    public Text HintUIText;

    [Header("Grid 참조")]
    public GridFireField gridFireField;

    [Header("레이 설정")]
    public float rayDistance = 5f;                  // 레이 감지 거리
    public Color rayColor = Color.red;              // 디버그 레이 색상

    private Vector3 Gizmoshitpoint;

    [Header("화재 타입")]
    [SerializeField]
    public FireType selectedFireType = FireType.A;
    public bool isElectricOff;
    public bool bigMap = false;

    private Coroutine coBucket;
    private Coroutine interactionSubwayDoor;
    #endregion

    void Awake()
    {
        EquipUI.SetActive(false);
        Hover_Name.SetActive(false);
        HoldingUI.SetActive(false);
        HintUI.SetActive(false);
        interaction_1.SetActive(false);
        interaction_2.SetActive(false);
        interaction_3.SetActive(false);
        isElectricOff = false;
    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;   // 마우스 커서 고정
        Cursor.visible = false;                     // 마우스 커서 숨김
        if(selectedFireType == FireType.Subway || selectedFireType == FireType.Building_1 || selectedFireType == FireType.Building_2)
        {
            bigMap = true;
            player.GetComponent<Player>().resultUI.isBIgMap = true;
        }
        else
        {
            bigMap = false;
            player.GetComponent<Player>().resultUI.isBIgMap = false;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (heldingItem != null)
            {
                dropItem();
            }
        }
    }
    void LateUpdate()
    {
        if(Time.timeScale == 1)
        {
            CameraMoving();
            CameraRay();
        }
    }

    // 카메라 회전 및 위치 이동
    public void CameraMoving()
    {
        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;
        pitch = Mathf.Clamp(pitch, pitchLimits.x, pitchLimits.y);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        transform.rotation = rotation;
        transform.position = player.transform.position + cameraOffset;
    }

    public void CameraRay()
    {
        Debug.DrawRay(transform.position, transform.forward * rayDistance, rayColor);

        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            Gizmoshitpoint = hit.point;
            fireExParticle.transform.LookAt(hit.point);

            if (Input.GetMouseButtonDown(1))
            {
                if (heldingItem != null)
                {
                    Debug.Log($"Held: {heldingItem.name}, Tag: {heldingItem.tag}");
                    if (heldingItem.CompareTag("Bucket"))
                    {
                        Debug.Log("Bucket 선택됨, useBucket 호출 시도");
                        useBucket(hit);
                    }
                }
            }
            if (Input.GetMouseButton(1))
            {
                if (heldingItem != null)
                {
                    if (heldingItem.CompareTag("FireEx"))
                    {
                        useFireEx(hit);
                    }
                }
            }
            else
            {
                if (fireExParticle.activeSelf)
                {
                    fireExParticle.SetActive(false);
                    SFXManager.Instance.StopSFXSpray();
                    spraying = false;
                }
            }
            Vector3 RaystartPos = this.transform.position;
            Vector3 RaytargetPos = hit.point;
            float distance = Vector3.Distance(RaystartPos, RaytargetPos);

            if (distance <= 2f)
            {
                //문 열기/닫기: F 키
                if (Input.GetKeyDown(KeyCode.F))
                {
                    if (hit.collider.CompareTag("Exit"))
                    {
                        interactionExit(hit);
                    }
                    if (hit.collider.CompareTag("canWater"))
                    {
                        waterBucket(hit);
                    }
                    if (hit.collider.CompareTag("button"))
                    {
                        HintUIText.text = "화재 시\n엘레베이터\n이용은\n매우\n위험합니다.";
                        showHint();
                    }
                    if (hit.collider.CompareTag("Door"))
                    {
                        MyDoor doorScript = hit.collider.GetComponent<MyDoor>();
                        doorScript.OpenDoor();
                    }
                    if (hit.collider.CompareTag("door"))
                    {
                        DoorInteraction doorScript = hit.collider.GetComponent<DoorInteraction>();
                        doorScript.openDoor();
                    }
                    if(hit.collider.gameObject.layer == LayerMask.NameToLayer("DroppedItem"))
                    {
                        holdItem(hit);
                    }
                    Debug.Log("여기0");
                    if (hit.collider.CompareTag("CKS"))
                    {
                        Debug.Log("여기1");
                        interactionCKS(hit);
                    }
                    if(hit.collider.CompareTag("SubwayExit"))
                    {
                        if (interactionSubwayDoor == null)
                        {
                            isIt = true;
                            interactionSubwayDoor = StartCoroutine(interactionSubwayExit(hit));
                        }
                    }
                    else
                    {
                        if (interactionSubwayDoor != null)
                        {
                            isIt = false;                // 코루틴 종료
                            HideInteractionUI();         // UI 비활성화
                            interactionSubwayDoor = null;
                        }
                    }
                }

                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("DroppedItem"))
                {
                    rayHitDefine(hit);
                }
                else
                {
                    EquipUI.SetActive(false);
                    Hover_Name.SetActive(false);
                }
            }
            else
            {
                if (interactionSubwayDoor != null)
                {
                    isIt = false;
                    HideInteractionUI();
                    interactionSubwayDoor = null;
                }
            }
        }
    }


    // 아이템 사용 - 소화기
    private void useFireEx(RaycastHit hit)
    {
        if (heldingItem == null || !heldingItem.GetComponent<Extinguisher>().canUserFireEx) return;

        Vector3 startPos = fireExParticle.transform.position;
        Vector3 targetPos = hit.point;

        // 거리 기반 지연 시간 계산 후 소화 코루틴 실행
        float speed = 10f; // 파티클 속도와 일치시켜야 자연스러움
        float distanceRay = Vector3.Distance(startPos, targetPos);
        float delay = distanceRay / speed;

        StartCoroutine(DelayedExtinguish(hit.point, delay));

        fireExParticle.transform.LookAt(hit.point); // ray 방향 따라 회전

        if (!spraying)
        {
            SFXManager.Instance.PlaySFXSpray(player.GetComponent<Player>().Spray);
            spraying = true;
        }

        if (!fireExParticle.activeSelf) fireExParticle.SetActive(true);
    }

    // 아이템 사용 - 양동이

    // 양동이 - 불 끄기
    private void useBucket(RaycastHit hit)
    {

        if (heldingItem == null) return;

        Bucket b = heldingItem.GetComponent<Bucket>();


        if (b.fullWater)
        {
            b.onAnimation();
            StartCoroutine(DelayedExtinguish(hit.point, 0.3f));
            StartCoroutine(waterBucketChangeName(0.3f));
            coBucket = null;
            b.fullWater = false;
            b.buckets[0].SetActive(true);
            b.buckets[4].SetActive(false);
        }
    }

    // 양동이 - 물 담기
    private void waterBucket(RaycastHit hit)
    {
        if (heldingItem == null) return;

        Bucket b = heldingItem.GetComponent<Bucket>();

        if (!b.fullWater && hit.collider.CompareTag("canWater"))
        {
            if (coBucket == null)
            {
                coBucket = StartCoroutine(heldingItem.GetComponent<Bucket>().watering());
                heldingItem.name = "WaterBucket";
                EquipItemName = "WaterBucket";

                heldingItem.transform.SetParent(null);

                heldingItem.transform.localScale = hit.collider.GetComponent<canWater>().itemScale;

                heldingItem.transform.SetParent(hit.collider.GetComponent<canWater>().itemPlacer.transform);

                heldingItem.transform.localPosition = Vector3.zero;
                heldingItem.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);

                Collider col = heldingItem.GetComponent<BoxCollider>();
                if (col != null) col.enabled = true;

                heldingItem.layer = LayerMask.NameToLayer("DroppedItem");

                hit.collider.GetComponent<canWater>().voidWaterFall();

                SFXManager.Instance.PlaySFX(player.GetComponent<Player>().WaterBucket);

                Equip_Info.SetActive(false);
                heldingItem = null;
                EquipItemName = "";
            }
        }
    }

    public IEnumerator waterBucketChangeName(float delay)
    {
        yield return new WaitForSeconds(delay);

        heldingItem.name = "Bucket";
        EquipItemName = "Bucket";
        equipInformation();
        coBucket = null;
    }

    // 상호작용 - 두꺼비집
    private void interactionCKS(RaycastHit hit)
    {
        Debug.Log("여기2");
        isElectricOff = true;
        hit.transform.GetComponent<CKS>().shutDownElectric();
        Debug.Log("여기3");
    }

    // 상호작용 - 탈출구
    private void interactionExit(RaycastHit hit)
    {
        MyDoor doorScript = hit.collider.GetComponent<MyDoor>();
        doorScript.IsopenDoor = !doorScript.IsopenDoor;

        Player playerCS = player.GetComponent<Player>();
        playerCS.resultUI.clearType = 1;
        playerCS.StartCoroutine(playerCS.DelayShowGameClearResult());
    }

    // 상호작용 - 지하철 출구
    private IEnumerator interactionSubwayExit(RaycastHit hit)
    {
        OpenDoor od = hit.transform.GetComponent<OpenDoor>();

        interaction_1.SetActive(true);
        interaction_2.SetActive(true);
        interaction_3.SetActive(true);

        while (isIt)
        {
            if (!od.check_1)
            {
                interactionQuestion.text = "방화 셔터가 내려와있다.";
                Equip_Info.GetComponent<RectTransform>().sizeDelta = new Vector2(915f, 75f);
                interactionAnswer_1.text = "자세히 살펴본다.";
                interactionAnswer_2.text = "돌아간다.";

                if (Input.GetKey(KeyCode.Alpha1))
                {
                    od.check_1 = true;
                    yield return new WaitForSeconds(0.4f);
                }
                else if (Input.GetKey(KeyCode.Alpha2) || Input.GetKey(KeyCode.Escape))
                {
                    HideInteractionUI();
                    isIt = false;
                }
            }
            else if (!od.check_2)
            {
                interactionQuestion.text = "방화 셔터에 문이 있다.";
                interactionAnswer_1.text = "힘을 주어 문을 민다.";
                interactionAnswer_2.text = "살짝 밀어본다.";

                if (Input.GetKey(KeyCode.Alpha1))
                {
                    od.check_2 = true;
                    od.openDoor();
                    HideInteractionUI();
                    isIt = false;
                }
                else if (Input.GetKey(KeyCode.Alpha2) || Input.GetKey(KeyCode.Escape))
                {
                    interactionQuestion.text = "열리지 않는다.";
                    interaction_2.SetActive(false);
                    interaction_3.SetActive(false);
                    StartCoroutine(interactionEnd(od));
                    isIt = false;
                }
            }
            yield return null;
        }
    }
    private void HideInteractionUI()
    {
        interaction_1.SetActive(false);
        interaction_2.SetActive(false);
        interaction_3.SetActive(false);
    }

    private IEnumerator interactionEnd(OpenDoor od)
    {
        od.check_1 = false;
        od.check_2 = false;
        od.check_3 = false;
        yield return new WaitForSeconds(1.5f);

        interaction_1.SetActive(false);

        interactionSubwayDoor = null;
    }

    // 아이템 획득 전체
    private void holdItem(RaycastHit hit)
    {
        if (heldingItem != null)
        {
            dropItem();
        }

        Vector3 scale = hit.transform.localScale;

        EquipItemName = hit.collider.gameObject.name;
        heldingItem = hit.collider.gameObject;

        // 부모 변경
        heldingItem.transform.SetParent(itemPlaer);

        // 레이어 변경
        heldingItem.layer = LayerMask.NameToLayer("Default");

        // 위치 및 회전 조정
        heldingItem.transform.localPosition = Vector3.zero;
        heldingItem.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        heldingItem.transform.localScale = scale;

        // Rigidbody나 Collider 조정
        Rigidbody rb = heldingItem.GetComponent<Rigidbody>();
        if (rb != null) Destroy(rb);
        Collider col = heldingItem.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        if (hit.collider.CompareTag("FireEx"))
        {
            if (heldingItem.name != "KType")
            {
                heldingItem.transform.localPosition = new Vector3(0f, -0.1f, 0f);
            }
            holdFireEx();
        }
        if (hit.collider.CompareTag("Bucket"))
        {
            heldingItem.transform.localPosition = new Vector3(0f, 0.1f, 0.2f);
        }
        equipInformation();
    }

    // 아이템 획득 - 소화기
    private void holdFireEx()
    {
        heldingItem.GetComponent<Extinguisher>().heldingItem = true;
    }

    // 아이템 버리기
    private void dropItem()
    {
        heldingItem.transform.SetParent(null);

        Vector3 dropPos = transform.position + transform.forward * 1f;
        heldingItem.transform.position = dropPos;

        if (heldingItem.CompareTag("FireEx"))
        {
            Collider col = heldingItem.GetComponent<MeshCollider>();
            if (col != null) col.enabled = true;
        }
        else
        {
            Collider col = heldingItem.GetComponent<BoxCollider>();
            if (col != null) col.enabled = true;
        }

        Rigidbody rb = heldingItem.GetComponent<Rigidbody>();
        if (rb == null) rb = heldingItem.AddComponent<Rigidbody>();



        rb.useGravity = true;
        rb.isKinematic = false;

        rb.AddForce(transform.forward * 2f, ForceMode.Impulse);

        if (heldingItem.CompareTag("FireEx"))
        {
            if (heldingItem.name == "KType")
            {
                heldingItem.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
            }
            else
            {
                heldingItem.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
            }
            Extinguisher ex = heldingItem.GetComponent<Extinguisher>();
            if (ex != null) ex.heldingItem = false;
        }
        else if (heldingItem.CompareTag("Bucket"))
        {
            heldingItem.transform.localScale = new Vector3(1f, 1f, 1f);
        }
        heldingItem.layer = LayerMask.NameToLayer("DroppedItem");

        Equip_Info.SetActive(false);
        heldingItem = null;
        EquipItemName = "";
    }

    // 불 끄기
    private IEnumerator DelayedExtinguish(Vector3 position, float delay)
    {
        Debug.Log("여기1");
        yield return new WaitForSeconds(delay);
        Debug.Log("여기2");

        Collider[] hits = Physics.OverlapSphere(position, extinguishRadius);
        Debug.Log("여기3");

        foreach (var col in hits)
        {
            if (col.CompareTag("Fire"))
            {
                Debug.Log("여기4");
                Vector3 pos = col.transform.position;
                int x = Mathf.RoundToInt(pos.x * 4f); // cellSize = 0.5f → x2
                int y = Mathf.RoundToInt(pos.z * 4f);

                Debug.Log("여기5");
                if (gridFireField != null && gridFireField.InBounds(x, y))
                {
                    Debug.Log("여기6");
                    var cell = gridFireField.grid[x, y];
                    if (cell != null)
                    {
                        Debug.Log("여기7");
                        switch (selectedFireType)
                        {
                            case FireType.A:
                                if (EquipItemName == "DryPowder")
                                {
                                    Debug.Log("여기8");
                                    cell.isFire = false;
                                    cell.canSpread = false;
                                    cell.isExtinguished = true;
                                    Destroy(col.gameObject, 0.5f);
                                }
                                if (EquipItemName == "WaterBucket")
                                {
                                    Debug.Log("여기8");
                                    cell.isFire = false;
                                    cell.canSpread = false;
                                    cell.isExtinguished = true;
                                    Destroy(col.gameObject, 0.5f);
                                }
                                else
                                {
                                    gridFireField.Wood = 260;
                                    gridFireField.Marvel = 265;
                                }
                                break;
                            case FireType.C:
                                if(EquipItemName == "WaterBucket")
                                {
                                    if (!isElectricOff)
                                    {
                                        player.GetComponent<Player>().CurHp = 0;
                                        player.GetComponent<Player>().isElectriced = true;
                                    }
                                    else
                                    {
                                        cell.isFire = false;
                                        cell.canSpread = false;
                                        cell.isExtinguished = true;
                                        Destroy(col.gameObject, 0.5f);
                                    }
                                    break;
                                }
                                else if (!isElectricOff)
                                {
                                    Debug.Log("신호는 받음");
                                    HintUIText.text = "전기 화재는\n소화 전\n전기를\n우선 차단";
                                    showHint();
                                    break;
                                }
                                if (EquipItemName == "Co2")
                                {
                                    cell.isFire = false;
                                    cell.canSpread = false;
                                    cell.isExtinguished = true;
                                    Destroy(col.gameObject, 0.5f);
                                }
                                else
                                {
                                    gridFireField.Wood = 260;
                                    gridFireField.Marvel = 265;
                                }
                                break;
                            case FireType.K:
                                if (EquipItemName == "KType")
                                {
                                    cell.isFire = false;
                                    cell.canSpread = false;
                                    cell.isExtinguished = true;
                                    Destroy(col.gameObject, 0.5f);
                                }
                                else if(EquipItemName == "WaterBucket")
                                {
                                    HintUIText.text = "기름 화재는\n물을 뿌리면\n위험하다.";
                                    showHint();
                                }
                                else
                                {
                                    gridFireField.Wood = 260;
                                    gridFireField.Marvel = 265;
                                    if(EquipItemName == "WaterBucket")
                                    {
                                        player.GetComponent<Player>().CurHp -= 10;
                                        SFXManager.Instance.PlaySFX(player.GetComponent<Player>().damages[0]);
                                    }
                                }
                                break;
                            case FireType.Subway:
                                break;
                        }
                    }
                }
            }
        }
    }

    // 힌트 호출
    public void showHint()
    {
        Debug.Log("showhint 호출");
        HintUI.GetComponent<HintUI>().isAlreadyShow = false;
        HintUI.SetActive(true);
    }

    // 아이템 획득 시 좌측 상단 문구
    private void equipInformation()
    {
        Equip_Info.SetActive(true);

        if (heldingItem.CompareTag("FireEx"))
        {
            switch (EquipItemName)
            {
                case "DryPowder":
                    Equip_Info.GetComponent<RectTransform>().sizeDelta = new Vector2(915f, 75f);
                    EquipUI_Info.text = "분말 소화기다. 일반 화재와 전기 화재에 효과적이다.";
                    break;
                case "Co2":
                    Equip_Info.GetComponent<RectTransform>().sizeDelta = new Vector2(820f, 75f);
                    EquipUI_Info.text = "이산화탄소 소화기다. 전기 화재에 효과적이다.";
                    break;
                case "KType":
                    Equip_Info.GetComponent<RectTransform>().sizeDelta = new Vector2(780f, 75f);
                    EquipUI_Info.text = "K급 소화기다. 주방 기름 화재에 효과적이다.";
                    break;
                default:
                    Equip_Info.GetComponent<RectTransform>().sizeDelta = new Vector2(330f, 75f);
                    EquipUI_Info.text = "알 수 없는 소화기";
                    break;
            }
        }
        else
        {
            switch (EquipItemName)
            {
                case "Bucket":
                    Equip_Info.GetComponent<RectTransform>().sizeDelta = new Vector2(550f, 75f);
                    EquipUI_Info.text = "양동이다. 무언가 담을 수 있다.";
                    break; 
                case "WaterBucket":
                    Equip_Info.GetComponent<RectTransform>().sizeDelta = new Vector2(810f, 75f);
                    EquipUI_Info.text = "물이 담긴 양동이다. 작은 불 정도는 끌 수 있다.";
                    break;
                default:
                    Equip_Info.GetComponent<RectTransform>().sizeDelta = new Vector2(290f, 75f);
                    EquipUI_Info.text = "알 수 없는 물건";
                    break;
            }
        }
    }

    // 아이템 ray 충돌 분류
    public void rayHitDefine(RaycastHit hit)
    {
        EquipUI.SetActive(true);
        Hover_Name.SetActive(true);

        string objectName = hit.collider.gameObject.name;

        switch (objectName)
        {
            case "DryPowder":
                Hover_Name.GetComponent<RectTransform>().sizeDelta = new Vector2(350f, 75f);
                EquipUI_Name_Text.text = "분말 소화기";
                break;
            case "Co2":
                Hover_Name.GetComponent<RectTransform>().sizeDelta = new Vector2(450f, 75f);
                EquipUI_Name_Text.text = "이산화탄소 소화기";
                break;
            case "KType":
                Hover_Name.GetComponent<RectTransform>().sizeDelta = new Vector2(300f, 75f);
                EquipUI_Name_Text.text = "K급 소화기";
                break;
            case "Bucket":
                Hover_Name.GetComponent<RectTransform>().sizeDelta = new Vector2(300f, 75f);
                EquipUI_Name_Text.text = "양동이";
                break;
            case "WaterBucket":
                Hover_Name.GetComponent<RectTransform>().sizeDelta = new Vector2(450f, 75f);
                EquipUI_Name_Text.text = "물이 담긴 양동이";
                break;
            default:
                Hover_Name.GetComponent<RectTransform>().sizeDelta = new Vector2(450f, 75f);
                EquipUI_Name_Text.text = "알 수 없는 소화기";
                break;
        }
    }

    void OnDrawGizmos()
    {
#if UNITY_EDITOR
        if (fireExParticle != null && heldingItem != null)
        {
            Gizmos.color = new Color(0f, 0.7f, 1f, 0.3f); // 반투명 파란색
            Gizmos.DrawSphere(Gizmoshitpoint, extinguishRadius); // extinguishRadius와 동일
        }
#endif
    }
}
