using UnityEngine;

/// <summary>
/// Decide en Start si los controles tactiles deben estar activos:
/// - En plataformas moviles (Android/iOS build nativo): siempre activos.
/// - En WebGL sobre celular o ventana angosta (ancho &lt; 900px): activos.
/// - En PC con ventana grande: inactivos.
/// Tambien expone SetManual para el toggle en Opciones.
/// </summary>
public class MobileControlsAutoToggle : MonoBehaviour
{
    [SerializeField] private int anchoMaximoDesktopParaMobile = 900;

    void Start()
    {
        bool esMobile = Application.isMobilePlatform || Screen.width < anchoMaximoDesktopParaMobile;
        Aplicar(esMobile);
    }

    public void SetManual(bool activo) { Aplicar(activo); }

    private void Aplicar(bool activo)
    {
        if (MobileInput.Instance != null)
            MobileInput.Instance.SetHabilitado(activo);
        else
            Debug.LogWarning("[MobileControlsAutoToggle] No hay MobileInput en escena.");
    }
}
