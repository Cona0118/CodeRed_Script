using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeEndImage : MonoBehaviour
{
    public Image targetImage;       // 교체할 UI Image
    public Sprite[] frames;         // 애니메이션에 쓸 이미지 배열
    void Start()
    {
        if (targetImage == null)
            targetImage = GetComponent<Image>();
    }

    public void changeImage(int index)
    {
        targetImage.sprite = frames[index];
    }
}
