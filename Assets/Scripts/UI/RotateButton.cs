using UnityEngine;
using UnityEngine.EventSystems;

public class RotateButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public int direction = -1;

    public void OnPointerDown(PointerEventData eventData)
    {
        EventManager.TriggerEvent("OnRotate", new EventParamInt { Value = direction });
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        EventManager.TriggerEvent("OnRotate", new EventParamInt { Value = 0 });
    }
}