using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class StagePanel : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler,
    IPointerDownHandler, IPointerUpHandler
{
    [Header("Stage Settings")]
    public bool isLocked = false;           // 잠금 여부
    public string gameSceneName = "MapSelect"; // 이동할 씬 이름

    public int one;
    public int two;

    [Header("UI References")]
    public Image panelImage;                // 패널 배경 (Outline 효과를 위해)
    public GameObject messagePopup;         // 메시지 팝업 패널 (비활성화 상태로 두기)
    public TMP_Text messageText;            // 메시지 텍스트

    private Outline outline;
    private bool isMessageShowing = false;  // 메시지창 표시 상태 확인용
    private bool isCooldown = false;        // 메시지 쿨타임

    private Vector3 originalScale;          // 패널 원래 크기
    private bool isPressed = false;         // 눌림 상태 확인
    private Coroutine scaleCoroutine;       // 스케일 애니메이션 코루틴

    //public AudioSource audioSource;  // 효과음 재생할 오디오소스
    public AudioClip hoverClip;
    public AudioClip clickClip;

    void Start()
    {
        // Outline 컴포넌트가 없으면 추가
        if (outline == null)
            outline = panelImage.gameObject.AddComponent<Outline>();

        outline = panelImage.GetComponent<Outline>();

        outline.enabled = false; // 시작 시 숨김

        if (messagePopup != null)
            messagePopup.SetActive(false);

        originalScale = transform.localScale; // 원래 크기 저장
    }

    // Hover In
    public void OnPointerEnter(PointerEventData eventData)
    {
        outline.enabled = true;
        outline.effectColor = Color.white;
        outline.effectDistance = new Vector2(one, two); // 테두리 두께
        SFXManager.Instance.PlaySFX(hoverClip);
    }

    // Hover Out
    public void OnPointerExit(PointerEventData eventData)
    {
        if(outline != null) outline.enabled = false;
    }

    // Click
    public void OnPointerClick(PointerEventData eventData)
    {
        // 메시지창이 떠있거나 쿨타임 중이면 아무 동작 안 함
        if (isMessageShowing || isCooldown) return;

        if (isLocked)
        {
            SFXManager.Instance.PlaySFX(clickClip);
            if (messagePopup != null)
            {
                messageText.text = "아직 오픈되지 않은 스테이지입니다";
                // 메시지 UI 표시 코루틴 실행
                StopAllCoroutines(); // 이전 코루틴 종료
                StartCoroutine(ShowAndHideMessageWithCooldown());
            }
        }
        // 잠기지 않은 경우 → 씬 전환은 OnPointerUp에서 실행
    }

    // 누를 때 패널 축소 (부드럽게)
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isLocked && !isMessageShowing && !isCooldown)
        {
            SFXManager.Instance.PlaySFX(clickClip);
            isPressed = true;
            StartScaleAnimation(originalScale * 0.9f, 0.15f);
        }
    }

    // 뗄 때 패널 복구 + 씬 전환
    public void OnPointerUp(PointerEventData eventData)
    {
        if (isPressed && !isLocked && !isMessageShowing && !isCooldown)
        {
            isPressed = false;
            StartScaleAnimation(originalScale, 0.15f);
            StartCoroutine(LoadSceneAfterDelay(0.2f));
        }
        else
        {
            StartScaleAnimation(originalScale, 0.15f);
            isPressed = false;
        }
    }

    // 스케일 애니메이션 실행
    private void StartScaleAnimation(Vector3 targetScale, float duration)
    {
        if (scaleCoroutine != null) StopCoroutine(scaleCoroutine);
        scaleCoroutine = StartCoroutine(ScaleAnimation(targetScale, duration));
    }

    private IEnumerator ScaleAnimation(Vector3 targetScale, float duration)
    {
        Vector3 startScale = transform.localScale;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = Mathf.SmoothStep(0f, 1f, t / duration);
            transform.localScale = Vector3.Lerp(startScale, targetScale, progress);
            yield return null;
        }
        transform.localScale = targetScale;
    }

    private IEnumerator LoadSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(gameSceneName);
    }

    // 메시지창 애니메이션 + 쿨타임
    private IEnumerator ShowAndHideMessageWithCooldown()
    {
        isMessageShowing = true;
        isCooldown = true; // 클릭과 동시에 쿨타임 시작

        RectTransform rt = messagePopup.GetComponent<RectTransform>();

        // 메시지 시작 위치와 목표 위치
        Vector3 startPos = new Vector3(0, -600f, 0);
        Vector3 targetPos = new Vector3(0, -400f, 0);

        // 메시지 활성화 및 시작 위치 설정
        messagePopup.SetActive(true);
        rt.anchoredPosition = startPos;

        // 위로 슬라이드 (0.3초)
        float t = 0f;
        float slideDuration = 0.3f;
        while (t < slideDuration)
        {
            t += Time.deltaTime;
            float progress = Mathf.SmoothStep(0f, 1f, t / slideDuration);
            rt.anchoredPosition = Vector3.Lerp(startPos, targetPos, progress);
            yield return null;
        }
        rt.anchoredPosition = targetPos;

        // 목표 위치에서 1초 대기
        yield return new WaitForSeconds(1f);

        // 아래로 슬라이드 (0.3초)
        t = 0f;
        while (t < slideDuration)
        {
            t += Time.deltaTime;
            float progress = Mathf.SmoothStep(0f, 1f, t / slideDuration);
            rt.anchoredPosition = Vector3.Lerp(targetPos, startPos, progress);
            yield return null;
        }

        rt.anchoredPosition = startPos;
        messagePopup.SetActive(false);
        isMessageShowing = false;

        // 쿨타임 적용 (0.5초)
        yield return new WaitForSeconds(0.5f);
        isCooldown = false;
    }
}
