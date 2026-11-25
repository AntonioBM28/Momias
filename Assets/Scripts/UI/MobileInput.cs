using UnityEngine;

/// <summary>
/// Puente unificado entre los controles tactiles (joystick + botones) y el resto del juego.
/// Cuando esta activo (Activo==true), los scripts de gameplay leen de aqui en lugar de Input.
/// Es singleton persistente (DontDestroyOnLoad) para sobrevivir cambios de escena.
/// </summary>
public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance { get; private set; }
    public static bool Activo => Instance != null && Instance.gameObject.activeInHierarchy && Instance.habilitado;

    [Header("Estado")]
    [SerializeField] private bool habilitado = false;

    // Valores leidos por PlayerController / PlayerAttack / etc.
    public float Horizontal { get; private set; }
    public bool Agachado { get; private set; }

    // Botones con pulso de 1 frame (equivalente a GetKeyDown)
    public bool SaltoDown { get; private set; }
    public bool AtaqueDown { get; private set; }
    public bool PausaDown { get; private set; }
    public bool CampanaDown { get; private set; }

    // Flags internos que setean los botones. Se consumen en LateUpdate.
    private bool saltoFlag, ataqueFlag, pausaFlag, campanaFlag;

    // Referencia al boton de campana para mostrarlo/ocultarlo segun contexto.
    [SerializeField] private GameObject botonCampana;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        if (botonCampana != null) botonCampana.SetActive(false);
    }

    void LateUpdate()
    {
        // Los "Down" se consumen: viven solo el frame en que el flag fue seteado.
        SaltoDown = saltoFlag;
        AtaqueDown = ataqueFlag;
        PausaDown = pausaFlag;
        CampanaDown = campanaFlag;

        saltoFlag = ataqueFlag = pausaFlag = campanaFlag = false;
    }

    // --- Setters que llaman los scripts de los controles ---

    public void SetHorizontal(float v) { Horizontal = Mathf.Clamp(v, -1f, 1f); }
    public void SetAgachado(bool v) { Agachado = v; }
    public void TriggerSalto() { saltoFlag = true; }
    public void TriggerAtaque() { ataqueFlag = true; }
    public void TriggerPausa() { pausaFlag = true; }
    public void TriggerCampana() { campanaFlag = true; }

    // --- API publica ---

    /// <summary>Activa o desactiva todo el sistema de controles moviles.</summary>
    public void SetHabilitado(bool valor)
    {
        habilitado = valor;
        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).gameObject.SetActive(valor);
        // El boton de campana queda oculto hasta que SacredBell lo pida.
        if (valor && botonCampana != null) botonCampana.SetActive(false);
    }

    /// <summary>Muestra u oculta el boton "Tomar Campana" (lo llama SacredBell).</summary>
    public static void SetCampanaVisible(bool visible)
    {
        if (Instance == null || Instance.botonCampana == null) return;
        if (!Instance.habilitado) return;
        Instance.botonCampana.SetActive(visible);
    }

    public void SetReferenciaBotonCampana(GameObject go) { botonCampana = go; }
}
