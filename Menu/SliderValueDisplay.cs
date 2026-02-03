using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderValueDisplay : MonoBehaviour
{
    public Slider slider;   // 연결할 Slider
    public TMP_Text valueText;  // 연결할 Text

    void Start()
    {
        // Slider 값 초기화
        slider.minValue = 0;
        slider.maxValue = 100;
        slider.value = 50; // 초기값 50으로 설정

        // 값 표시
        UpdateText(slider.value);

        // Slider 값이 바뀔 때마다 UpdateText 호출
        slider.onValueChanged.AddListener(UpdateText);
    }

    void UpdateText(float value)
    {
        valueText.text = Mathf.RoundToInt(value).ToString(); // 정수로 표시
    }
}
