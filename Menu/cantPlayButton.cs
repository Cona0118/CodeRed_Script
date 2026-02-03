using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

[RequireComponent(typeof(Image))]
public class cantPlayButton : MonoBehaviour,
    IPointerEnterHandler, IPointerDownHandler, IPointerUpHandler
{
    private Image targetImage;
    private Color originalColor;
    private Vector3 originalScale;

    [Header("SFX")]
    public AudioClip hoverClip;
    public AudioClip clickClip;

    [Header("Visual")]
    [Range(0.5f, 1f)] public float pressScale = 0.95f; // 눌렀을 때 크기 비율
    [Range(0f, 1f)] public float darkenAmount = 0.3f; // 색 어둡게

    private bool isMessageShowing = false;  // 메시지창 표시 상태 확인용
    private bool isCooldown = false;        // 메시지 쿨타임
    public GameObject messagePopup;         // 메시지 팝업 패널 (비활성화 상태로 두기)
    public Text messageText;            // 메시지 텍스트


    void Awake()
    {
        targetImage = GetComponent<Image>();
        originalColor = targetImage.color;
        originalScale = transform.localScale;
        if (messagePopup != null)
            messagePopup.SetActive(false);
    }

    // 마우스가 버튼 위로 올라갔을 때
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (SFXManager.Instance != null && hoverClip != null)
            SFXManager.Instance.PlaySFX(hoverClip);
    }

    // 버튼을 누르는 순간
    public void OnPointerDown(PointerEventData eventData)
    {
       // Debug.Log("Button Pressed: " + gameObject.name);
        Color darker = originalColor * (1f - darkenAmount);
        darker.a = originalColor.a; // 알파값 유지
        targetImage.color = darker;

        transform.localScale = originalScale * pressScale;
    }

    // 버튼에서 손 뗄 때
    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("Button Pressed: " + gameObject.name);
        if (SFXManager.Instance != null && clickClip != null)
            SFXManager.Instance.PlaySFX(clickClip);

        targetImage.color = originalColor;
        transform.localScale = originalScale;

        // 메시지창이 떠있거나 쿨타임 중이면 아무 동작 안 함
        if (isMessageShowing || isCooldown) return;

        if (messagePopup != null)
        {
            messageText.text
                = "이전 맵을 먼저 클리어 해주세요.";
            // 메시지 UI 표시 코루틴 실행
            StopAllCoroutines(); // 이전 코루틴 종료
            StartCoroutine(ShowAndHideMessageWithCooldown());
        }
        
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
