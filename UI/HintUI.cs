using UnityEngine;
using System.Collections;

public class HintUI : MonoBehaviour
{
    public RectTransform uiTransform; // 움직일 UI (예: HintImage)
    [Header("위치 좌표 직접 입력")]
    public Vector3 inPos;   // 화면 안 위치
    public Vector3 outPos; // 화면 밖 위치

    public float moveDuration = 1f;   // 이동 시간
    public float stayDuration = 3f;   // 화면 안에서 유지 시간

    public bool isAlreadyShow = false;

    private Coroutine show;

    void OnEnable()
    {
        if (!isAlreadyShow)
        {
            if (show == null)
            {
                uiTransform.anchoredPosition = outPos;
                show = StartCoroutine(MoveRoutine());
            }
        }
    }

    void OnDisable()
    {
        Debug.Log("HintUI 비활성화됨");
    }

    public IEnumerator MoveRoutine()
    {

        float elapsed = 0f;
        Debug.Log($"moveDuration={moveDuration}");

        while (elapsed < moveDuration)
        {
            Debug.Log("첫번째 while");
            elapsed += Time.deltaTime;
            float t = elapsed / moveDuration;
            uiTransform.anchoredPosition = Vector3.Lerp(outPos, inPos, t);
            yield return null;
        }
        uiTransform.anchoredPosition = inPos;

        Debug.Log($"anchoredPosition={uiTransform.anchoredPosition}");
        yield return new WaitForSeconds(stayDuration);

        elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveDuration;
            uiTransform.anchoredPosition = Vector3.Lerp(inPos, outPos, t);
            yield return null;
        }

        uiTransform.anchoredPosition = outPos;
        Debug.Log($"anchoredPosition={uiTransform.anchoredPosition}");

        isAlreadyShow = true;
        show = null;
        gameObject.SetActive(false);
    }
}