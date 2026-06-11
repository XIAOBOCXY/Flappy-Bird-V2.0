using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 手机端射击按钮，按住开火
/// </summary>
public class MobileFireButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static MobileFireButton Instance;

    public bool IsPressed { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        IsPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        IsPressed = false;
    }
}
