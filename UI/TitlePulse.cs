using UnityEngine;
using TMPro;

public class TitlePulse : MonoBehaviour
{
    public float scaleAmount = 1.1f;   // 최대 커질 비율
    public float speed = 2f;           // 커졌다 줄어드는 속도

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        // Mathf.Sin으로 부드럽게 반복 ( -1 ~ 1 )
        float pulse = (Mathf.Sin(Time.time * speed) + 1f) / 2f; // 0 ~ 1
        float scale = Mathf.Lerp(1f, scaleAmount, pulse);

        transform.localScale = originalScale * scale;
    }
}
