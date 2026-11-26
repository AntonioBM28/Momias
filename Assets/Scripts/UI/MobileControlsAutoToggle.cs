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
        // Deteccion robusta para WebGL: en navegador Screen.width casi siempre da 1280
        // (resolucion del canvas), asi que lo principal es si el dispositivo soporta touch.
        // - Celular real o emulador de celular (DevTools): touchSupported = true.
        // - PC/laptop sin touch: false -> controles ocultos, teclado funciona.
        bool esMobile = Application.isMobilePlatform
                     || Input.touchSupported
                     || Screen.width < anchoMaximoDesktopParaMobile;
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
