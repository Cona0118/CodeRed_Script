using TMPro;
using UnityEngine;

public class OutlineText : MonoBehaviour
{
    public TMP_Text tmpText;

    void Start()
    {
        // 테두리 두께
        tmpText.outlineWidth = 0.2f;
        // 테두리 색상
        tmpText.outlineColor = Color.black;
    }
}
