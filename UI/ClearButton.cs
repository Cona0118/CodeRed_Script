using UnityEngine;
using UnityEngine.EventSystems;

public class ClearButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public MapButtonController target;  // 부모(상위) 컨트롤러

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (target != null) target.OnHoverEnter();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (target != null) target.OnHoverExit();
    }
}
