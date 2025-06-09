using UnityEngine;
using UnityEngine.EventSystems;

public class UIInputBlocker : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        PlayerInputScript.Instance.SetInputEnabled(false);
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        PlayerInputScript.Instance.SetInputEnabled(true);
    }
}
