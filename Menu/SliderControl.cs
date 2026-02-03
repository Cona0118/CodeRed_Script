using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SliderControl : MonoBehaviour
{
    public Slider slider;        // 연결할 Slider
    public Image fillImage;      // Fill Area → Fill (Image) 연결

    public enum VolumeType { BGM, SFX }   // 구분용
    public VolumeType volumeType;         // 인스펙터에서 지정

    private string volumeKey; // PlayerPrefs에 저장할 키

    void Start()
    {
        // 슬라이더 범위 설정
        slider.minValue = 0;
        slider.maxValue = 100;

        // 타입별 키 지정
        if (volumeType == VolumeType.BGM)
            volumeKey = "BGMVolume";
        else
            volumeKey = "SFXVolume";

        // 저장된 값 불러오기 (없으면 100)
        float savedVolume = PlayerPrefs.GetFloat(volumeKey, 100f);
        slider.value = savedVolume;

        // 이벤트 등록
        slider.onValueChanged.AddListener(ChangeVolume);

        // 초기 적용
        ChangeVolume(savedVolume);
    }

    void Update()
    {
        float t = slider.normalizedValue; // 0 ~ 1 값 (Min~Max 자동 변환)

        // 0일 때 노랑, 0.5일 때 주황, 1일 때 빨강
        if (t < 0.5f)
        {
            // 노랑 → 주황
            fillImage.color = Color.Lerp(Color.yellow, new Color(1f, 0.5f, 0f), t * 2f);
        }
        else
        {
            // 주황 → 빨강
            fillImage.color = Color.Lerp(new Color(1f, 0.5f, 0f), Color.red, (t - 0.5f) * 2f);
        }
    }

    void ChangeVolume(float value)
    {
        // 저장
        PlayerPrefs.SetFloat(volumeKey, value);
        PlayerPrefs.Save();

        // 즉시 적용
        if (SFXManager.Instance != null)
        {
            if (volumeType == VolumeType.BGM)
            {
                SFXManager.Instance.SetBGMVolume(value / 100f);
            }
            else
            {
                SFXManager.Instance.SetSFXVolume(value / 100f);
            }
        }
    }
}
