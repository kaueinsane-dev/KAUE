using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

/// <summary>
/// FASE 3 - Celular: Botão de segurar.
/// Coloque este script no botão CORRER. Enquanto o dedo está apertado,
/// ele dispara onDown. Quando solta, dispara onUp.
/// No Inspector, ligue onDown no MobileControls.OnRunDown e
/// onUp no MobileControls.OnRunUp. Ou ligue direto no
/// PlayerController.SetRunHeld, com true em onDown e false em onUp.
/// Compatível com Unity 2022.3 LTS. Não depende de nenhum outro script.
/// </summary>
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [Header("Eventos de segurar")]
    public UnityEvent onDown;
    public UnityEvent onUp;

    public bool IsHeld { get; private set; }

    public void OnPointerDown(PointerEventData eventData)
    {
        IsHeld = true;
        if (onDown != null) onDown.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Release();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Release();
    }

    private void Release()
    {
        if (!IsHeld) return;
        IsHeld = false;
        if (onUp != null) onUp.Invoke();
    }
}
