using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// FASE 1 — Joystick virtual para celular.
/// IBeginDragHandler / IDragHandler / IEndDragHandler.
/// Expõe Vector2 Direction (x = esquerda/direita, y = frente/trás).
/// </summary>
public class MobileJoystick : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Referências (criadas pelo SetupFase1)")]
    public RectTransform background;
    public RectTransform knob;

    [Header("Ajuste")]
    public float radius = 90f;
    public float deadZone = 0.12f;

    private Vector2 direction = Vector2.zero;
    private Vector2 center = Vector2.zero;

    public Vector2 Direction { get { return direction; } }
    public bool IsActive { get { return direction.sqrMagnitude > 0.01f; } }

    private void Awake()
    {
        if (background == null) background = GetComponent<RectTransform>();
        if (knob != null && background != null)
        {
            center = background.anchoredPosition;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (background == null || knob == null) return;

        Vector2 pos;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out pos))
        {
            Vector2 clamped = Vector2.ClampMagnitude(pos, radius);
            knob.anchoredPosition = clamped;
            Vector2 raw = new Vector2(clamped.x / radius, clamped.y / radius);
            // Zona morta: tremida de dedo no centro não anda o Kaue.
            direction = raw.magnitude < deadZone ? Vector2.zero : raw;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        ResetJoystick();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetJoystick();
    }

    private void ResetJoystick()
    {
        direction = Vector2.zero;
        if (knob != null) knob.anchoredPosition = Vector2.zero;
    }
}
