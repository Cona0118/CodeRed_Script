using UnityEngine;

public class Save : MonoBehaviour
{
    public static Save instance;

    // 0=Disable, 1=Able, 2=Clear (기존 int 값과 일치하게)
    public enum StageState { Disable = 0, Able = 1, Clear = 2 }

    public int Stage_1_1 = 1;
    public int Stage_1_2 = 0;
    public int Stage_1_3 = 0;
    public int Stage_1_4 = 0;
    public int Stage_2_1 = 0;
    public int Stage_2_2 = 0;
    public int Stage_2_3 = 0;

    public int Stage_1_1_Score = 0;
    public int Stage_1_2_Score = 0;
    public int Stage_1_3_Score = 0;
    public int Stage_1_4_Score = 0;
    public int Stage_2_1_Score = 0;
    public int Stage_2_2_Score = 0;
    public int Stage_2_3_Score = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 스테이지 ID를 드롭다운으로 고르기 위한 enum
    public enum StageId { Stage_1_1, Stage_1_2, Stage_1_3, Stage_1_4, Stage_2_1, Stage_2_2, Stage_2_3 }

    // 외부에서 스테이지 상태 얻기
    public StageState GetState(StageId id)
    {
        switch (id)
        {
            case StageId.Stage_1_1: return (StageState)Stage_1_1;
            case StageId.Stage_1_2: return (StageState)Stage_1_2;
            case StageId.Stage_1_3: return (StageState)Stage_1_3;
            case StageId.Stage_1_4: return (StageState)Stage_1_4;
            case StageId.Stage_2_1: return (StageState)Stage_2_1;
            case StageId.Stage_2_2: return (StageState)Stage_2_2;
            case StageId.Stage_2_3: return (StageState)Stage_2_3;
        }
        return StageState.Disable;
    }

    // 외부에서 저장값 갱신할 때 쓰는 setter
    public void SetState(StageId id, StageState state)
    {
        int v = (int)state;
        switch (id)
        {
            case StageId.Stage_1_1: Stage_1_1 = v; break;
            case StageId.Stage_1_2: Stage_1_2 = v; break;
            case StageId.Stage_1_3: Stage_1_3 = v; break;
            case StageId.Stage_1_4: Stage_1_4 = v; break;
            case StageId.Stage_2_1: Stage_2_1 = v; break;
            case StageId.Stage_2_2: Stage_2_2 = v; break;
            case StageId.Stage_2_3: Stage_2_3 = v; break;
        }
    }

    public void SetScore(StageId id, int score)
    {
        switch (id)
        {
            case StageId.Stage_1_1: Stage_1_1_Score = score; break;
            case StageId.Stage_1_2: Stage_1_2_Score = score; break;
            case StageId.Stage_1_3: Stage_1_3_Score = score; break;
            case StageId.Stage_1_4: Stage_1_4_Score = score; break;
            case StageId.Stage_2_1: Stage_2_1_Score = score; break;
            case StageId.Stage_2_2: Stage_2_2_Score = score; break;
            case StageId.Stage_2_3: Stage_2_3_Score = score; break;
        }
    }
    public int GetScore(StageId id)
    {
        switch (id)
        {
            case StageId.Stage_1_1: return Stage_1_1_Score;
            case StageId.Stage_1_2: return Stage_1_2_Score;
            case StageId.Stage_1_3: return Stage_1_3_Score;
            case StageId.Stage_1_4: return Stage_1_4_Score;
            case StageId.Stage_2_1: return Stage_2_1_Score;
            case StageId.Stage_2_2: return Stage_2_2_Score;
            case StageId.Stage_2_3: return Stage_2_3_Score;
        }
        return 0;
    }
}
