using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Image))]
public class PlayButton : MonoBehaviour,
    IPointerEnterHandler, IPointerDownHandler, IPointerUpHandler
{
    private Image targetImage;
    private Color originalColor;
    private Vector3 originalScale;

    [Header("SFX")]
    public AudioClip hoverClip;
    public AudioClip clickClip;

    [Header("Visual")]
    [Range(0.5f, 1f)] public float pressScale = 0.95f; // 눌렀을 때 크기 비율
    [Range(0f, 1f)] public float darkenAmount = 0.3f; // 색 어둡게

    [Header("Scene Settings")]
    public string sceneToLoad; // 버튼마다 Inspector에서 다르게 지정

    void Awake()
    {
        targetImage = GetComponent<Image>();
        originalColor = targetImage.color;
        originalScale = transform.localScale;
    }

    // 마우스가 버튼 위로 올라갔을 때
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (SFXManager.Instance != null && hoverClip != null)
            SFXManager.Instance.PlaySFX(hoverClip);
    }

    // 버튼을 누르는 순간
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Button Pressed: " + gameObject.name);
        Color darker = originalColor * (1f - darkenAmount);
        darker.a = originalColor.a; // 알파값 유지
        targetImage.color = darker;

        transform.localScale = originalScale * pressScale;
    }

    // 버튼에서 손 뗄 때
    public void OnPointerUp(PointerEventData eventData)
    {
        if (SFXManager.Instance != null && clickClip != null)
            SFXManager.Instance.PlaySFX(clickClip);

        targetImage.color = originalColor;
        transform.localScale = originalScale;

        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }

    }
}
