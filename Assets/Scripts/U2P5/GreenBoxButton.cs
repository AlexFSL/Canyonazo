using UnityEngine;
using UnityEngine.EventSystems;

public class GreenBoxButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public CannonHandlerV3 handler;

    public void OnPointerDown(PointerEventData eventData)
    {
        handler.ChargeShot();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        handler.Shoot();
    }
}
