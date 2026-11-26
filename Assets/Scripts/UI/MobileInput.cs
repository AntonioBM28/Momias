using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Puente unificado entre los controles tactiles (joystick + botones) y el gameplay.
/// Singleton persistente (DontDestroyOnLoad). Los controles solo se MUESTRAN en escenas
/// de nivel (Nivel*); en Menu e Historia se ocultan para no tapar la UI / cutscenes.
/// </summary>
public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance { get; private set; }
    public static bool Activo => Instance != null && Instance.habilitado && Instance.visibleAhora;

    [Header("Estado")]
    [Tooltip("True si el dispositivo debe usar controles tactiles (lo decide MobileControlsAutoToggle).")]
    [SerializeField] private bool habilitado = false;

    // Si los controles estan visibles en la escena actual (solo en niveles).
    private bool visibleAhora = false;

    public float Horizontal { get; private set; }
    public bool Agachado { get; private set; }
    public bool SaltoDown { get; private set; }
    public bool AtaqueDown { get; private set; }
    public bool PausaDown { get; private set; }
    public bool CampanaDown { get; private set; }

    private bool saltoFlag, ataqueFlag, pausaFlag, campanaFlag;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        AplicarVisibilidad();
    }

    void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene s, LoadSceneMode m) { AplicarVisibilidad(); }

    void LateUpdate()
    {
        SaltoDown = saltoFlag;
        AtaqueDown = ataqueFlag;
        PausaDown = pausaFlag;
        CampanaDown = campanaFlag;
        saltoFlag = ataqueFlag = pausaFlag = campanaFlag = false;
    }

    // --- Setters que llaman joystick y botones ---
    public void SetHorizontal(float v) { Horizontal = Mathf.Clamp(v, -1f, 1f); }
    public void SetAgachado(bool v) { Agachado = v; }
    public void TriggerSalto() { saltoFlag = true; }
    public void TriggerAtaque() { ataqueFlag = true; }
    public void TriggerPausa() { pausaFlag = true; }
    public void TriggerCampana() { campanaFlag = true; }

    // --- API ---

    /// <summary>Activa/desactiva el sistema completo (lo llama el AutoToggle segun el dispositivo).</summary>
    public void SetHabilitado(bool valor)
    {
        habilitado = valor;
        AplicarVisibilidad();
    }

    /// <summary>Muestra los controles solo en escenas de nivel; los oculta en Menu/Historia.</summary>
    private void AplicarVisibilidad()
    {
        string escena = SceneManager.GetActiveScene().name;
        bool esNivel = !string.IsNullOrEmpty(escena) && escena.StartsWith("Nivel");
        visibleAhora = habilitado && esNivel;

        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).gameObject.SetActive(visibleAhora);

        if (!visibleAhora)
        {
            // Resetear valores para que un joystick residual no mueva a Diego.
            Horizontal = 0f; Agachado = false;
            saltoFlag = ataqueFlag = pausaFlag = campanaFlag = false;
        }
    }
}
