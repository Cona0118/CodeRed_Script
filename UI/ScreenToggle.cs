using UnityEngine;
using UnityEngine.UI;

public class ScreenToggle : MonoBehaviour
{
    [Header("버튼 UI")]
    public Button fullscreenButton;
    public Button windowedButton;

    private Color normalColor = Color.gray;
    private Color activeColor = Color.green;

    void Start()
    {
        // 실행 시 현재 모드 반영
        ApplyCurrentMode(Screen.fullScreen);
    }

    public void SetFullscreenMode()
    {
        Screen.fullScreen = true;
        ApplyCurrentMode(true);
    }

    public void SetWindowedMode()
    {
        Screen.fullScreen = false;
        ApplyCurrentMode(false);
    }

    private void ApplyCurrentMode(bool isFullscreen)
    {
        if (isFullscreen)
        {
            fullscreenButton.image.color = activeColor;
            windowedButton.image.color = normalColor;
        }
        else
        {
            fullscreenButton.image.color = normalColor;
            windowedButton.image.color = activeColor;
        }
    }

    public void ResetStage()
    {
        Save.instance.Stage_1_1 = 1;
        Save.instance.Stage_1_2 = 0;
        Save.instance.Stage_1_3 = 0;
        Save.instance.Stage_1_4 = 0;
        Save.instance.Stage_2_1 = 0;
        Save.instance.Stage_2_2 = 0;
        Save.instance.Stage_2_3 = 0;
    }

    public void OpenAllStage()
    {
        if (Save.instance.Stage_1_1 == 0) Save.instance.Stage_1_1 = 1;
        if (Save.instance.Stage_1_2 == 0) Save.instance.Stage_1_2 = 1;
        if (Save.instance.Stage_1_3 == 0) Save.instance.Stage_1_3 = 1;
        if (Save.instance.Stage_1_4 == 0) Save.instance.Stage_1_4 = 1;
        if (Save.instance.Stage_2_1 == 0) Save.instance.Stage_2_1 = 1;
        if (Save.instance.Stage_2_2 == 0) Save.instance.Stage_2_2 = 1;
        if (Save.instance.Stage_2_3 == 0) Save.instance.Stage_2_3 = 1;
    }
}
