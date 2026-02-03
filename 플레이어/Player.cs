using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [Header("이동 관련")]
    public float movespeed;                       // 이동 속도
    public float sprintspeed;
    public new Camera camera;                     // 플레이어 시점 카메라
    public float gravity = -9.81f;                // 중력 가속도
    public float crouchMultiplier = 1f;           // 앉기 시 배율
    public float smokeMultiplier = 1f;            // 연기 속 배율
    public bool isWalking = false;
    public bool isWalkingSound = false;

    [Header("앉기 관련")]
    public bool isCrouching = false;
    public float standHeight = 1.0f;
    public float crouchHeight = 0.5f;
    public float crouchCenterY = 0.25f;

    [Header("체력 관련")]
    public float MaxHp = 50.0f;
    public float CurHp;
    public float FireDamage;
    public float DamageTimer = 0.0f;
    public Image InformDamage;
    private Color inforDamageColor;
    public bool isDead = false;
    public int damageCNT = 0;
    public bool isElectriced = false;

    [Header("연기 관련")]
    public float totalSmokeExoposureTime = 0f;  // 총 노출 시간
    public float smokeExposureTime = 0f; // 연기 노출 누적 시간
    public float maxSmokeTime = 30f;      // 최대 노출 시간 (이후 최대 둔화)
    public float chokeTimer = 0.0f;
    public float minMoveSpeed = 0.5f;    // 최저 이동 속도
    private float originalMoveSpeed;     // 원래 이동 속도 저장
    private bool isInSmoke = false;
    private bool isFirstSmoke = true;

    [Header("시야 및 흐림 관련")]
    public float originalFOV = 60f;
    public float minFOV = 30f;
    public float fovLerpSpeed = 3f;

    public Image smokeOverlay; // 오버레이 이미지 (Canvas 상)
    public float maxOverlayAlpha = 0.4f;      // 최대 흐림 알파
    private Coroutine smokeCoroutine;

    [Header("UI오브젝트")]
    public ResultUI resultUI;
    public bool gameCleared = false;
    public GameObject[] fireObjects;
    public UITimer uiTimer;

    public CharacterController controller;
    public Vector3 velocity;                     // 중력 적용 속도

    [Header("카메라")]
    public CameraController cmControl;

    [Header("페이드 인/아웃")]
    public Image Fadeout;
    public float fadeDuration;
    public bool finished = false;

    public Save.StageId stageId;
    public Save.StageId nextStageId;

    [Header("사운드")]
    public AudioClip InGamebgm;
    public AudioClip Spray;
    public AudioClip Clear;
    public AudioClip Fail;
    public AudioClip[] damages;
    public AudioClip WaterBucket;
    public AudioClip Walking;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        originalMoveSpeed = movespeed;
        sprintspeed = 2f * originalMoveSpeed;
        originalFOV = camera.fieldOfView;
        CurHp = MaxHp;

        inforDamageColor = InformDamage.color;

        if (camera == null)
        {
            camera = Camera.main;
        }
        if (Fadeout != null)
        {
            fadeDuration = 4f;
            StartCoroutine(FadeIn());
        }
        if (SFXManager.Instance != null) SFXManager.Instance.PlayBGM(InGamebgm);
    }

    void Update()
    {
        Crouch();
        MoveByCameraDirection();

        CheckDeath();
        CheckFireClear();

        if (!finished)
        {
            if (cmControl.bigMap)
            {
                float t = Mathf.Clamp01(uiTimer.elapsedTime / uiTimer.duration);

                // 화면 흐림 (알파값 조절)
                if (smokeOverlay != null)
                {
                    Color c = smokeOverlay.color;
                    c.a = Mathf.Lerp(0f, maxOverlayAlpha, t);
                    smokeOverlay.color = c;
                }

                totalSmokeExoposureTime += Time.deltaTime;
                smokeExposureTime += Time.deltaTime;
            }
            else
            {
                SmokeExposure();
                if (!isInSmoke)
                {
                    if (smokeCoroutine != null)
                    {
                        StopCoroutine(smokeCoroutine);
                        smokeCoroutine = null;
                    }
                    if (smokeExposureTime >= maxSmokeTime)
                    {
                        chokeTimer += Time.deltaTime;
                    }
                    else
                    {
                        chokeTimer = 0.0f;
                    }
                }
            }
        }

        if (DamageTimer < 1.1f)
        {
            DamageTimer += Time.deltaTime;
        }
    }

    public void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Fire"))
        {
            Debug.Log("불이랑 충돌");
            ReceiveDamage(FireDamage);
            if (DamageTimer >= 1.1f)
            {
                if (SFXManager.Instance != null) SFXManager.Instance.PlaySFX(damages[damageCNT]);
                damageCNT++;
                if (damageCNT > 4)
                {
                    damageCNT = 0;
                }

                DamageTimer = 0.0f;
                StartCoroutine(InformFireDamage(inforDamageColor));
            }
        }

        if (!cmControl.bigMap)
        {

            if (other.CompareTag("Smoke"))
            {
                if (isFirstSmoke)
                {
                    cmControl.HintUIText.text = "연기에 노출되면\n위험하다!\n연기를 피해\n대피/소화를\n하자!";
                    cmControl.showHint();
                    isFirstSmoke = false;
                }
                if (smokeCoroutine == null) // 이미 코루틴 실행 중인지 확인
                    smokeCoroutine = StartCoroutine(enterSmoke());
            }
        }
    }

    #region 이동
    void FinalSpeed()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            movespeed = sprintspeed * crouchMultiplier * smokeMultiplier;

            if (SFXManager.Instance != null) SFXManager.Instance.sfxSourceWalk.pitch = 1.5f;
        }
        else
        {
            movespeed = originalMoveSpeed * crouchMultiplier * smokeMultiplier;
            if (SFXManager.Instance != null) SFXManager.Instance.sfxSourceWalk.pitch = 1.0f;
        }
    }
    void MoveByCameraDirection()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // 카메라 기준 이동 방향 계산
        Vector3 cameraForward = camera.transform.forward;
        Vector3 cameraRight = camera.transform.right;
        cameraForward.y = 0f;
        cameraRight.y = 0f;
        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 movedir = (cameraForward * v + cameraRight * h) * movespeed;

        // 중력 적용
        if (controller.isGrounded)
        {
            velocity.y = 0f;
        }
        velocity.y += gravity * Time.deltaTime;

        // 최종 이동 벡터
        Vector3 finalMove = movedir + velocity;

        controller.Move(finalMove * Time.deltaTime);

        if (Mathf.Abs(h) > 0.01f || Mathf.Abs(v) > 0.01f)
        {
            isWalking = true;
        }
        else
        {
            isWalking = false;
        }

        if (isWalking && !isWalkingSound)
        {
            if (SFXManager.Instance != null) SFXManager.Instance.PlaySFXWalk(Walking);
            isWalkingSound = true;
        }
        if (!isWalking)
        {
            if (SFXManager.Instance != null) SFXManager.Instance.StopSFXWalk();
            isWalkingSound = false;
        }
    }
    #endregion

    #region 앉기
    void Crouch()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            isCrouching = !isCrouching;

            if (isCrouching)
            {
                transform.position -= new Vector3(0, 0.6f, 0);
                controller.height = crouchHeight;
                controller.center = new Vector3(0, crouchCenterY, 0);
                crouchMultiplier = 0.6f;
            }
            else
            {
                transform.position += new Vector3(0, 0.6f, 0);
                controller.height = standHeight;
                controller.center = new Vector3(0, 0, 0);
                crouchMultiplier = 0.9f;
            }
        }

        FinalSpeed();
    }
    #endregion

    #region 피격
    public void ReceiveDamage(float dmg)
    {
        CurHp = Mathf.Max(CurHp - dmg, 0);
    }

    IEnumerator InformFireDamage(Color c)
    {
        InformDamage.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        InformDamage.gameObject.SetActive(false);
    }
    #endregion

    #region 연기 노출
    public void SmokeExposure()
    {
        float t = Mathf.Clamp01(smokeExposureTime / maxSmokeTime);

        // 이동 속도 배율 감소
        smokeMultiplier = Mathf.Lerp(1f, minMoveSpeed / originalMoveSpeed, t);

        // 시야 좁아짐
        float targetFOV = Mathf.Lerp(originalFOV, minFOV, t);
        camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, targetFOV, Time.deltaTime * fovLerpSpeed);

        // 화면 흐림 (알파값 조절)
        if (smokeOverlay != null)
        {
            Color c = smokeOverlay.color;
            c.a = Mathf.Lerp(0f, maxOverlayAlpha, t);
            smokeOverlay.color = c;
        }

        // 연기에서 벗어나면 회복
        if (!isInSmoke && smokeExposureTime > 0f)
        {
            smokeExposureTime -= Time.deltaTime / 3f;
            smokeExposureTime = Mathf.Max(smokeExposureTime, 0f);
        }

        // 트리거에서 항상 초기화
        isInSmoke = false;
        FinalSpeed();
    }

    public IEnumerator enterSmoke()
    {
        isInSmoke = true;
        while (true)
        {
            Debug.Log("연기 데미지 Tick");
            totalSmokeExoposureTime += Time.deltaTime;
            smokeExposureTime += Time.deltaTime;
            smokeExposureTime = Mathf.Clamp(smokeExposureTime, 0f, maxSmokeTime);

            yield return null; // 매 프레임 갱신
        }
    }
    #endregion

    #region 페이드 인/아웃
    public IEnumerator FadeIn()
    {
        // 처음에는 검은 화면으로 설정
        Fadeout.gameObject.SetActive(true);
        Color color = Fadeout.color;
        color.a = 1f;
        Fadeout.color = color;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            Fadeout.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }

        // 완전히 투명해지면 꺼버림
        color.a = 0f;
        Fadeout.color = color;
        Fadeout.gameObject.SetActive(false);
    }

    public IEnumerator FadeOut()
    {
        // 처음에는 투명에서 시작
        Fadeout.gameObject.SetActive(true);
        Color color = Fadeout.color;
        color.a = 0f;
        Fadeout.color = color;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            Fadeout.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }

        // 완전히 검은 화면
        color.a = 1f;
        Fadeout.color = color;
    }
    #endregion

    #region 죽음 체크
    public void CheckDeath()
    {
        if (!isDead && ((CurHp <= 0 || chokeTimer >= 30.0f) || uiTimer.elapsedTime >= uiTimer.duration))
        {
            isDead = true;

            StartCoroutine(DeathSequence());
        }
    }

    public IEnumerator DeathSequence()
    {
        fadeDuration = 1f;

        yield return StartCoroutine(FadeOut());

        Time.timeScale = 0f; // 시간 멈춤
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        cmControl.Equip_Info.SetActive(false);
        cmControl.ControlUI.SetActive(false);

        if (resultUI != null)
        {
            resultUI.hp = (int)Mathf.Round(CurHp);
            resultUI.smokeMinutes = Mathf.FloorToInt(totalSmokeExoposureTime / 60f);
            resultUI.smokeSeconds = Mathf.FloorToInt(totalSmokeExoposureTime % 60f);
            if (isElectriced)
            {
                resultUI.overType = 1;
            }
            else
            {
                resultUI.overType = 0;
            }
            setResultInfo();
            resultUI.ShowGameOverResult(); // 게임오버 UI 호출
        }


        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.StopBGM(); // BGM 중지

            SFXManager.Instance.PlaySFX(Fail); // 실패 효과음 재생
        }

        yield return StartCoroutine(FadeIn());
    }
    #endregion

    #region 클리어 체크
    void CheckFireClear()
    {
        if (!gameCleared)
        {
            fireObjects = GameObject.FindGameObjectsWithTag("Fire");
            if (fireObjects.Length == 0)
            {
                gameCleared = true; // 한 번만 실행
                resultUI.clearType = 0;
                StartCoroutine(DelayShowGameClearResult());
            }
        }
    }

    public IEnumerator DelayShowGameClearResult()
    {
        fadeDuration = 1f;

        Save.instance.SetState(stageId, Save.StageState.Clear);

        if(stageId != Save.StageId.Stage_2_3)
        {
            Save.instance.SetState(nextStageId, Save.StageState.Able);
        }

        yield return StartCoroutine(FadeOut());

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        cmControl.Equip_Info.SetActive(false);
        cmControl.ControlUI.SetActive(false);

        if (resultUI != null)
        {
            resultUI.hp = Mathf.FloorToInt(CurHp);
            resultUI.smokeMinutes = Mathf.FloorToInt(totalSmokeExoposureTime / 60f);
            resultUI.smokeSeconds = Mathf.FloorToInt(totalSmokeExoposureTime % 60f);
            setResultInfo();

            if (SFXManager.Instance != null)
            {
                SFXManager.Instance.StopBGM(); // BGM 중지
                SFXManager.Instance.PlaySFX(Clear); // 클리어 효과음 재생
            }
            resultUI.ShowGameClearResult();

            yield return StartCoroutine(FadeIn());
        }
    }
    #endregion

    public void setResultInfo()
    {
        switch (cmControl.selectedFireType)
        {
            case FireType.A:
                resultUI.InfoText.text = "일반 화재의 경우\n나무, 종이 등\n일반 가연물에서\n발생하기 때문에\n물, 분말 소화기를\n사용하여\n진화할 수 있다.";
                break;
            case FireType.C:
                resultUI.InfoText.text = "전기 화재의 경우\n두꺼비집을\n내리지 않고\n진화하는 경우\n감전, 재발화가\n가능하기 때문에\n반드시 두꺼비집을\n내리고\nCO2, 분말 소화기를\n사용해야한다.";
                break;
            case FireType.K:
                resultUI.InfoText.text = "기름 화재의 경우\nK급 소화기를 제외한\n다른 종류의 소화기를\n사용할 경우\n잔불이 남거나\n더욱 번지기 때문에\n반드시\nK급 소화기를\n사용해야한다.";
                break;
            case FireType.Subway:
                resultUI.InfoText.text = "2022년 이전 설치된\n방화셔터의 경우\n출입구가 같이 설치된\n일체형 방화셔터가 다수 존재한다.";
                break;
            case FireType.Building_1:
                resultUI.InfoText.text = "화재 발생 시\n엘레베이터는\n정전, 오작으로 인해\n갇히거나\n불, 연기에\n노출되기 쉽다.\n반드시\n계단으로 대피하자.";
                break;
            case FireType.Building_2:
                resultUI.InfoText.text = "아래층에서\n불이 올라와 계단을\n이용하지 못하는 경우\n침착하게\n완강기 등 피난도구를\n이용하거나\n옥상으로 대피하여\n구조대를 기다리자!";
                break;
        }
    }
}
