using UnityEngine;
using UnityEngine.UI; // Text를 쓸 거라 필요
using System;

public class UITimer : MonoBehaviour
{
    [Header("타이머")]
    public float elapsedTime = 0f;
    public float First_Trumpet = 5.0f;
    public float Second_Trumpet = 15.0f;
    public float duration = 90f;
    private bool isRunning = true;

    public void Start()
    {
    }
    void Update()
    {
        if (isRunning)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    void UpdateTimerUI()
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(elapsedTime);
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void ResetTimer()
    {
        elapsedTime = 0f;
        UpdateTimerUI();
    }
}
