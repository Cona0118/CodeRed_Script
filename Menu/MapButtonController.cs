using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class MapButtonController : MonoBehaviour
{
    public GameObject buttonDisable;
    public GameObject buttonAble;
    public GameObject buttonClear;

    // 이 컨트롤러가 대표하는 스테이지 선택
    public Save.StageId stageId;

    [SerializeField]
    private TextMeshProUGUI clearLabel;

    private Save.StageState currentState;

    void OnEnable()
    {
        if (clearLabel == null && buttonClear != null)
            clearLabel = buttonClear.GetComponentInChildren<TextMeshProUGUI>(true);

        RefreshFromSave();
    }

    public void RefreshFromSave()
    {
        if (Save.instance == null)
        {
            Debug.LogWarning("[MapButtonController] Save.instance가 없음");
            return;
        }

        var state = Save.instance.GetState(stageId);
        Apply(state);
    }

    void Apply(Save.StageState state)
    {
        currentState = state;

        // 전부 끄고
        buttonDisable.SetActive(false);
        buttonAble.SetActive(false);
        buttonClear.SetActive(false);

        // 해당 상태만 켜기
        switch (state)
        {
            case Save.StageState.Disable: buttonDisable.SetActive(true); break;
            case Save.StageState.Able: buttonAble.SetActive(true); break;
            case Save.StageState.Clear: buttonClear.SetActive(true); break;
        }
    }

    public void OnHoverEnter()
    {
        if (currentState == Save.StageState.Clear && Save.instance != null && clearLabel != null)
        {
            int score = Save.instance.GetScore(stageId);
            clearLabel.text = "Score : " + score.ToString(); // 호버 중 점수 표시
        }
    }

    public void OnHoverExit()
    {
        if (currentState == Save.StageState.Clear && clearLabel != null)
            clearLabel.text = "Clear"; // 호버 빠지면 원래 문구로
    }
}
