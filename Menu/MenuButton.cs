using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private TextMeshProUGUI tmpText;
    private Vector3 originalScale;
    private Vector3 targetScale;

    [Header("버튼 설정")]
    public ButtonType buttonType;

    [SerializeField] private string sceneName = "StageSelect";   // START용
    [SerializeField] private RectTransform optionPanel;        // OPTION용
    [SerializeField] private GameObject dimPanel;              // DimPanel
    [SerializeField] private TextMeshProUGUI optionText;       // 옵션창 내부 텍스트 클릭용

    [HideInInspector] public bool optionOpen = false;         // 옵션창 상태
    private bool optionClosing = false;                        // 옵션창 내려가는 상태

    [Header("애니메이션")]

    [SerializeField] private float scaleFactor = 1.2f;  // Hover 시 커지는 비율
    [SerializeField] private float scaleSpeed = 5f;     // Hover 속도
    [SerializeField] private float slideSpeed = 5f;     // 옵션창 슬라이드 속도

    [Header("사운드")]
    public AudioClip LobbyBGM;
    public AudioClip hoverClip;
    public AudioClip clickClip;

    public enum ButtonType { Start, Option, Exit }

    void Start()
    {
        tmpText = GetComponent<TextMeshProUGUI>();
        originalScale = transform.localScale;
        targetScale = originalScale;

        if (dimPanel != null)
            dimPanel.SetActive(false);

        // 옵션창 내부 텍스트 클릭 이벤트 연결
        if (optionText != null)
        {
            var trigger = optionText.gameObject.AddComponent<OptionTextClick>();
            trigger.optionPanel = optionPanel;
            trigger.dimPanel = dimPanel;
            trigger.menuButton = this; // 상태 공유
        }

        if(optionPanel != null)
        {
            optionPanel.anchoredPosition = new Vector2(0, -Screen.height);
        }
        SFXManager.Instance.PlayBGM(LobbyBGM);
    }

    void Update()
    {
        // Hover 애니메이션
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * scaleSpeed);

        // 옵션창 슬라이드 애니메이션
        if (buttonType == ButtonType.Option && optionPanel != null)
        {
            Vector2 targetPos;

            if (optionOpen)
            {
                // 옵션창 올라오기
                targetPos = Vector2.zero;
                optionClosing = false;
            }
            else if (optionClosing)
            {
                // 옵션창 내려가기
                targetPos = new Vector2(0, -Screen.height);
            }
            else
            {
                // 아무 것도 안 함
                return;
            }

            // Lerp로 천천히 이동
            optionPanel.anchoredPosition = Vector2.Lerp(optionPanel.anchoredPosition, targetPos, Time.unscaledDeltaTime * slideSpeed);

            // 내려갈 때 거의 도착하면 애니메이션 종료
            if (optionClosing && Vector2.Distance(optionPanel.anchoredPosition, targetPos) < 0.1f)
            {
                optionClosing = false;
                optionPanel.anchoredPosition = targetPos;
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = originalScale * scaleFactor;
        SFXManager.Instance.PlaySFX(hoverClip);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(SFXManager.Instance != null)
        {
            SFXManager.Instance.PlaySFX(clickClip);
        }
        switch (buttonType)
        {
            case ButtonType.Start:
                SFXManager.Instance.StopBGM();
                SceneManager.LoadScene(sceneName);
                break;

            case ButtonType.Option:
                optionOpen = !optionOpen;

                if (dimPanel != null)
                    dimPanel.SetActive(optionOpen); // DimPanel 바로 켜기/끄기
                break;

            case ButtonType.Exit:
                Application.Quit();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#endif
                break;
        }
    }

    // 옵션창을 내려가는 함수 (옵션 텍스트 클릭 시 호출)
    public void CloseOptionPanel()
    {
        if (optionPanel != null)
            optionClosing = true;

        optionOpen = false;

        if (dimPanel != null)
            dimPanel.SetActive(false);
    }
}

// 옵션 텍스트 클릭용 스크립트
public class OptionTextClick : MonoBehaviour, IPointerClickHandler
{
    [HideInInspector] public RectTransform optionPanel;
    [HideInInspector] public GameObject dimPanel;
    [HideInInspector] public MenuButton menuButton;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (menuButton != null)
            menuButton.CloseOptionPanel();
    }
}
