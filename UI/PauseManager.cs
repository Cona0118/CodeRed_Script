using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("연결 오브젝트")]
    [SerializeField] private RectTransform pausePanel;
    [SerializeField] private RectTransform optionPanel;// 옵션 패널
    [SerializeField] private GameObject dimPanel;       // 딤 처리 패널

    [Header("애니메이션 설정")]
    [SerializeField] private float slideSpeed = 5f;     // 슬라이드 속도
    [SerializeField] private Vector2 shownPos = Vector2.zero;      // 보여질 위치
    [SerializeField] private Vector2 hiddenPos = new Vector2(0, -1080f); // 숨겨질 위치(해상도에 맞게 조정)

    [Header("버튼 설정")]
    public Button resumeButton;
    public Button optionButton;
    public Button optionCloseButton;
    public Button mainButton;

    private Coroutine optionCoroutine;

    [HideInInspector] public bool optionOpen = false;         // 옵션창 상태

    private bool isPaused = false;
    private bool isAnimating = false;

    void Start()
    {
        if (pausePanel != null)
            pausePanel.anchoredPosition = hiddenPos;

        if (dimPanel != null)
            dimPanel.SetActive(false);

        resumeButton.onClick.AddListener(OnResume);
        optionButton.onClick.AddListener(OnOption);
        optionCloseButton.onClick.AddListener(OnOption);
        mainButton.onClick.AddListener(OnMainMenu);
    }

    void Update()
    {
        // ESC 눌러서 토글
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }


        // 슬라이드 애니메이션
        if (isAnimating && pausePanel != null)
        {
            Vector2 targetPos = isPaused ? shownPos : hiddenPos;
            pausePanel.anchoredPosition = Vector2.Lerp(pausePanel.anchoredPosition, targetPos, Time.unscaledDeltaTime * slideSpeed);

            if (!isPaused && dimPanel != null)
                dimPanel.SetActive(false);

            if (Vector2.Distance(pausePanel.anchoredPosition, targetPos) < 0.1f)
            {
                pausePanel.anchoredPosition = targetPos;
                isAnimating = false;
            }
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        isAnimating = true;

        if (isPaused)
        {
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (dimPanel != null)
                dimPanel.SetActive(true);

            optionOpen = false;

            if (optionPanel != null)
            {
                optionPanel.anchoredPosition = hiddenPos;
            }
        }
        else
        {
            optionOpen = false;
            if (optionPanel != null)
            {
                optionPanel.anchoredPosition = hiddenPos;
            }

            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
    private void OnResume()
    {
        TogglePause(); // 다시 게임으로
    }

    private void OnMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScene");
    }
    private void OnOption()
    {
        if (!isPaused) return;
        Debug.Log("OnOption 클릭됨, 현재 optionOpen = " + optionOpen);
        optionOpen = !optionOpen;
        Debug.Log("변경 후 optionOpen = " + optionOpen);

        // 이전 코루틴이 돌고 있다면 중단
        if (optionCoroutine != null)
        {
            StopCoroutine(optionCoroutine);
            optionCoroutine = null;
        }

        if (optionPanel != null)
        {
            if (optionOpen)
            {
                // 열기: 즉시 활성화하고 위로 올라오게
                // 혹시 도중에 중간 위치에 멈췄을 경우 대비
                optionCoroutine = StartCoroutine(OpenOptionPanel());
            }
            else
            {
                // 닫기: 부드럽게 내려가며 비활성화
                optionCoroutine = StartCoroutine(CloseOptionPanel());
            }
        }
    }

    private IEnumerator OpenOptionPanel()
    {
        Vector2 targetPos = shownPos;

        while (Vector2.Distance(optionPanel.anchoredPosition, targetPos) > 0.1f)
        {
            optionPanel.anchoredPosition = Vector2.Lerp(
                optionPanel.anchoredPosition, targetPos, Time.unscaledDeltaTime * slideSpeed);
            yield return null;
        }

        optionPanel.anchoredPosition = targetPos;
        optionCoroutine = null; //끝났다고 표시
    }

    private IEnumerator CloseOptionPanel()
    {
        Vector2 targetPos = hiddenPos;

        while (Vector2.Distance(optionPanel.anchoredPosition, targetPos) > 0.1f)
        {
            optionPanel.anchoredPosition = Vector2.Lerp(
                optionPanel.anchoredPosition, targetPos, Time.unscaledDeltaTime * slideSpeed);
            yield return null;
        }

        optionPanel.anchoredPosition = targetPos;
        optionCoroutine = null; //끝났다고 표시
    }
}
