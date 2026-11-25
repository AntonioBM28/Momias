using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Joystick virtual simple sin dependencias externas.
/// El fondo (RectTransform de este componente) es el "pad" fijo; el hijo asignado
/// como stick se mueve con el drag y vuelve al centro al soltar.
/// Expone el vector normalizado a MobileInput en Update.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [Header("Referencias")]
    [SerializeField] private RectTransform stick;

    [Header("Config")]
    [Tooltip("Umbral para considerar 'joystick abajo' como quiere agacharse.")]
    [SerializeField] private float umbralAgachar = 0.5f;
    [Tooltip("Zona muerta del eje horizontal para evitar jitter al centrar.")]
    [SerializeField] private float deadzone = 0.15f;

    private RectTransform padRect;
    private Vector2 inputVector; // -1..1 en X e Y
    private float radioPad;

    void Awake()
    {
        padRect = GetComponent<RectTransform>();
        // Radio = mitad del ancho del pad (asumimos circular).
        radioPad = padRect.sizeDelta.x * 0.5f;
    }

    void Update()
    {
        if (MobileInput.Instance == null) return;
        float h = Mathf.Abs(inputVector.x) < deadzone ? 0f : inputVector.x;
        MobileInput.Instance.SetHorizontal(h);
        MobileInput.Instance.SetAgachado(inputVector.y < -umbralAgachar);
    }

    public void OnPointerDown(PointerEventData eventData) { OnDrag(eventData); }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                padRect, eventData.position, eventData.pressEventCamera, out local))
            return;

        // Clamp al circulo del pad.
        Vector2 clamped = Vector2.ClampMagnitude(local, radioPad);
        if (stick != null) stick.anchoredPosition = clamped;

        inputVector = radioPad > 0f ? clamped / radioPad : Vector2.zero;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        inputVector = Vector2.zero;
        if (stick != null) stick.anchoredPosition = Vector2.zero;
    }
}
