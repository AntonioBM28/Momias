using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Boton tactil que al presionarse dispara un pulso ("Down") en MobileInput.
/// Pensado para Saltar, Atacar, Pausa y Campana. Tambien da un pequeño feedback visual
/// (alpha mas opaco mientras esta presionado).
/// </summary>
[RequireComponent(typeof(UnityEngine.UI.Image))]
public class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum AccionTipo { Saltar, Atacar, Pausa, Campana }

    [SerializeField] private AccionTipo accion;
    [SerializeField] private float alphaIdle = 0.55f;
    [SerializeField] private float alphaPressed = 0.9f;

    private UnityEngine.UI.Image img;

    void Awake()
    {
        img = GetComponent<UnityEngine.UI.Image>();
        SetAlpha(alphaIdle);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (MobileInput.Instance == null) return;
        switch (accion)
        {
            case AccionTipo.Saltar:  MobileInput.Instance.TriggerSalto(); break;
            case AccionTipo.Atacar:  MobileInput.Instance.TriggerAtaque(); break;
            case AccionTipo.Pausa:   MobileInput.Instance.TriggerPausa(); break;
            case AccionTipo.Campana: MobileInput.Instance.TriggerCampana(); break;
        }
        SetAlpha(alphaPressed);
    }

    public void OnPointerUp(PointerEventData eventData) { SetAlpha(alphaIdle); }

    private void SetAlpha(float a)
    {
        if (img == null) return;
        Color c = img.color; c.a = a; img.color = c;
    }

    public void SetAccion(AccionTipo a) { accion = a; }
}
