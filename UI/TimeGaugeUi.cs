using UnityEngine;
using UnityEngine.UI;

public class TimeGaugeUi : MonoBehaviour
{
    public UITimer uiTimer;

    public Slider gaugeSlider;       // 연결한 Slider
    public float duration = 300f;    // 총 시간 (초)
    public float gaugeMultipler = 1f;
    public GameObject SliderArea;
    public Image Image_Y;
    public Image Image_O;
    public Image Image_R;

    void Start()
    {
        if (uiTimer != null)
        {
            duration = uiTimer.duration;
        }
        SliderArea.GetComponent<RectTransform>().sizeDelta = new Vector2(duration * gaugeMultipler, 100f);
        gaugeSlider.maxValue = duration;
        gaugeSlider.minValue = 0f;
        gaugeSlider.value = 0f;      // 시작 시 왼쪽에서 시작하도록 설정
        Image_Y.rectTransform.localPosition = new Vector3(-duration / 2 * gaugeMultipler, 0f, 0f);
        Image_Y.rectTransform.sizeDelta = new Vector2(uiTimer.First_Trumpet * gaugeMultipler, 50f);
        Image_O.rectTransform.localPosition = new Vector3((uiTimer.First_Trumpet - duration / 2) * gaugeMultipler, 0f, 0f);
        Image_O.rectTransform.sizeDelta = new Vector2((uiTimer.Second_Trumpet - uiTimer.First_Trumpet) * gaugeMultipler, 50f);
        Image_R.rectTransform.localPosition = new Vector3((uiTimer.Second_Trumpet - duration / 2)* gaugeMultipler, 0f, 0f);
        Image_R.rectTransform.sizeDelta = new Vector2((duration - uiTimer.Second_Trumpet) * gaugeMultipler, 50f);
    }

    void Update()
    {
        if(gaugeSlider != null)
        {
            gaugeSlider.value = uiTimer.elapsedTime;
        }
    }
}
