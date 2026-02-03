using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseUIButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private Vector3 originalScale;
    private Vector3 targetScale;
    [SerializeField] private float scaleFactor = 1.2f;
    [SerializeField] private float scaleSpeed = 5f;

    [Header("사운드")]
    public AudioClip hoverClip;
    public AudioClip clickClip;

    void Start()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    void Update()
    {
        // Hover 애니메이션 (TimeScale=0에서도 동작하도록)
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * scaleSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = originalScale * scaleFactor;
        if (SFXManager.Instance != null)
            SFXManager.Instance.PlaySFX(hoverClip);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance.PlaySFX(clickClip);
    }
}