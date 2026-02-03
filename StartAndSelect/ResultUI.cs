using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ResultUI : MonoBehaviour
{
    #region 변수
    public Player playerCS;

    public StageTimer stageTimer; // 타이머 연결
    public Image ClearPanel; // 클리어 패널
    public Image OverPanel; // 오버 패널

    public GameObject playTimePanel;
    public GameObject HpPanel;
    public GameObject SmokePanel;
    public GameObject ScorePanel;
    public GameObject Button;
    public GameObject Info;

    public Text playTimeText;
    public Text HpText;
    public Text InSmokeTimeText;
    public Text ScoreText;
    public Text InfoText;

    public bool finished;
    public bool minutebool;
    public bool secondbool;
    public bool hpbool;
    public bool smokebool;
    public bool scorebool;

    public float timer1;
    public float timer2;

    public int minutes = 0;
    public int seconds = 0;
    public int hp = 0;
    public int smokeMinutes = 0;
    public int smokeSeconds = 0;
    public int score = 0;

    public int clearType = 0;
    public int overType = 0;

    public int result = 0; // 0: 실패 1: 클리어

    public bool isBIgMap = false;

    private Coroutine sequenceCoroutine;
    private bool skipRequested = false;
    #endregion

    void Start()
    {
        ClearPanel.gameObject.SetActive(false); // 처음에는 꺼두기
        OverPanel.gameObject.SetActive(false); // 처음에는 꺼두기
        playTimePanel.SetActive(false);
        HpPanel.SetActive(false);
        SmokePanel.SetActive(false);
        ScorePanel.SetActive(false);
        Info.SetActive(false);
        Button.SetActive(false);

        finished = false;
        minutebool = true;
        secondbool = true;
        hpbool = false;
        smokebool = false;
        scorebool = false;
    }
    void Update()
    {
        if (sequenceCoroutine != null && Input.GetMouseButtonDown(0) && !skipRequested)
        {
            skipRequested = true;
            if (sequenceCoroutine != null)
                StopCoroutine(sequenceCoroutine);

            minutes = stageTimer.GetPlayMinute();
            seconds = stageTimer.GetPlaySeconds();

            playTimeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            HpText.text = string.Format("{0} / 50", hp);
            InSmokeTimeText.text = string.Format("{0:00}:{1:00}", smokeMinutes, smokeSeconds);
            ScoreText.text = score.ToString();

            ActiveAll();
        }
    }

    // 성공
    public void ShowGameClearResult()
    {
        stageTimer.StopTimer();
        ClearPanel.GetComponent<ChangeEndImage>().changeImage(clearType);
        ClearPanel.gameObject.SetActive(true);

        result = 1;

        UpdateScoreText();
    }

    // 실패
    public void ShowGameOverResult()
    {
        stageTimer.StopTimer();
        OverPanel.GetComponent<ChangeEndImage>().changeImage(overType);
        OverPanel.gameObject.SetActive(true);

        result = 0;

        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        /*
        playTimePanel.SetActive(true);
        HpPanel.SetActive(true);
        SmokePanel.SetActive(true);
        ScorePanel.SetActive(true);
        Info.SetActive(true);
        Button.SetActive(true);


        playTimeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        HpText.text = string.Format("{0} / 50", hp);
        InSmokeTimeText.text = string.Format("{0:00}:{1:00}", smokeMinutes, smokeSeconds);

        */
        minutes = stageTimer.GetPlayMinute();
        seconds = stageTimer.GetPlaySeconds();

        int safePlayTime = Mathf.Max(0, (minutes * 60 + seconds - 30));
        int safeSmokeTime = Mathf.Max(0, (smokeMinutes * 60 + seconds));

        if (hp == 0)
        {
            score = 0;
        }
        else
        {
            score = Mathf.Max(0, 100 - (safePlayTime / 2) - 50 + hp - (safeSmokeTime / 10));
            Debug.Log(safePlayTime / 2);
            Debug.Log(safeSmokeTime / 10);
        }

        if (!isBIgMap && clearType == 1)
        {
            score -= 30;
        }

        if (Save.instance != null && result == 1)
            Save.instance.SetScore(playerCS.stageId, score);

        sequenceCoroutine = StartCoroutine(PlayClearSequence());
    }

    IEnumerator PlayClearSequence()
    {
        // 시간
        yield return StartCoroutine(CountUpTime(playTimePanel, playTimeText, minutes, seconds, 1f));

        if (skipRequested) yield break;

        // 0.25초 대기
        yield return new WaitForSecondsRealtime(0.25f);

        if (skipRequested) yield break;

        // 체력
        yield return StartCoroutine(CountUpHp(HpPanel, HpText, hp, 1f));

        if (skipRequested) yield break;

        // 연기 시간
        yield return StartCoroutine(CountUpTime(SmokePanel, InSmokeTimeText, smokeMinutes, smokeSeconds, 1f));

        if (skipRequested) yield break;

        // 0.25초 대기
        yield return new WaitForSecondsRealtime(0.25f);

        if (skipRequested) yield break;

        // 점수
        if (result == 1){
            yield return StartCoroutine(CountUpScore(ScorePanel, ScoreText, score, 1f));

            if (skipRequested) yield break;
        }

        // 5. 버튼 2개 나타나기
        ActiveAll();
    }

    public void ActiveAll()
    {
        playTimePanel.SetActive(true);
        HpPanel.SetActive(true);
        SmokePanel.SetActive(true);
        Info.SetActive(true);
        Button.SetActive(true);

        if(result == 1)
        {
            ScorePanel.SetActive(true);
        }
    }

    IEnumerator CountUpTime(GameObject obj, Text text, int minutes, int seconds, float duration)
    {
        int startSeconds = 0;
        int targetTotalSeconds = minutes * 60 + seconds;
        float elapsed = 0f;

        obj.SetActive(true);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            int currentSeconds = Mathf.RoundToInt(Mathf.Lerp(startSeconds, targetTotalSeconds, t));

            int m = currentSeconds / 60;
            int s = currentSeconds % 60;
            text.text = string.Format("{0:00}:{1:00}", m, s);

            yield return null;
        }

        text.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    IEnumerator CountUpHp(GameObject obj, Text text, int target, float duration)
    {
        int start = 0;
        float elapsed = 0f;

        obj.gameObject.SetActive(true);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            int current = Mathf.RoundToInt(Mathf.Lerp(start, target, t));
            text.text = string.Format("{0} / 50", current);
            yield return null;
        }
    }

    IEnumerator CountUpScore(GameObject obj, Text text, int target, float duration)
    {
        int start = 0;
        float elapsed = 0f;

        obj.gameObject.SetActive(true);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            int current = Mathf.RoundToInt(Mathf.Lerp(start, target, t));
            // text.text = string.Format("{0}", current);
            text.text = current.ToString();

            yield return null;
        }
    }
}
