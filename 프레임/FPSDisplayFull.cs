using UnityEngine;

public class FPSDisplayFull : MonoBehaviour
{
    float deltaTime = 0.0f;

    float totalTime = 0.0f;
    int frameCount = 0;

    float minFPS = float.MaxValue;
    float maxFPS = float.MinValue;

    float elapsedTime = 0f;
    bool trackingStarted = false;

    void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        deltaTime += (dt - deltaTime) * 0.1f;

        float currentFPS = 1.0f / dt;
        elapsedTime += dt;

        if (elapsedTime >= 5f)
        {
            if (!trackingStarted)
            {
                // 시작 지점 리셋
                trackingStarted = true;
                totalTime = 0f;
                frameCount = 0;
                minFPS = float.MaxValue;
                maxFPS = float.MinValue;
            }

            // min/max/avg 계산 시작
            totalTime += dt;
            frameCount++;

            minFPS = Mathf.Min(minFPS, currentFPS);
            maxFPS = Mathf.Max(maxFPS, currentFPS);
        }
    }

    void OnGUI()
    {
        float currentFPS = 1.0f / deltaTime;
        float avgFPS = trackingStarted && frameCount > 0 ? frameCount / totalTime : 0f;

        int w = Screen.width, h = Screen.height;
        GUIStyle style = new GUIStyle();

        Rect rect = new Rect(10, 10, w, h * 4 / 100);
        style.alignment = TextAnchor.UpperLeft;
        style.fontSize = h * 2 / 50;
        style.normal.textColor = Color.white;

        string text = $"FPS\nCurrent: {currentFPS:0.0}";

        if (trackingStarted)
        {
            text += $"\nAverage: {avgFPS:0.0}\nMin: {minFPS:0.0}\nMax: {maxFPS:0.0}";
        }
        else
        {
            text += "\nAverage: (starts at 5s)\nMin/Max: (starts at 5s)";
        }

        GUI.Label(rect, text, style);
    }
}
