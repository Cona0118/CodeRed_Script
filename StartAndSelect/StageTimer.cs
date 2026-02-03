using UnityEngine;

public class StageTimer : MonoBehaviour
{
    private float startTime;
    private float endTime;
    public float PlayTime { get; private set; }

    void Start()
    {
        StartTimer();
    }

    public void StartTimer()
    {
        startTime = Time.time;
    }

    public void StopTimer()
    {
        endTime = Time.time;
        PlayTime = endTime - startTime;
    }

    public int GetPlayMinute()
    {
        return Mathf.FloorToInt(PlayTime / 60f);
    }

    public int GetPlaySeconds()
    {
        return Mathf.FloorToInt(PlayTime % 60f);
    }
}
