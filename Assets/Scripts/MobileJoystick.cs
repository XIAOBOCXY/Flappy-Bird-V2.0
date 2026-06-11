using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 手机端虚拟摇杆，拖拽控制方向
/// </summary>
public class MobileJoystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public static MobileJoystick Instance;

    public RectTransform background;
    public RectTransform handle;
    public float maxRadius = 100f;

    private Vector2 inputDirection;

    void Awake()
    {
        Instance = this;
    }

    public Vector2 Direction => inputDirection;

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out localPoint))
        {
            Vector2 clamped = Vector2.ClampMagnitude(localPoint, maxRadius);
            handle.anchoredPosition = clamped;
            inputDirection = clamped / maxRadius;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        handle.anchoredPosition = Vector2.zero;
        inputDirection = Vector2.zero;
    }
}
