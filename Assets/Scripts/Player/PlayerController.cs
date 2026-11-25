using UnityEngine;

/// <summary>
/// Controlador de Diego con escala base ajustable (para que se vea mas grande).
/// Chunk 1: ahora respeta estado del GameManager (no lee input en Pausa/GameOver/Victory)
/// y acepta W tambien como tecla de salto (ademas de Espacio).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 5f;
    [SerializeField] private float velocidadAgachado = 1.5f;
    [SerializeField] private float fuerzaSalto = 13f;

    [Header("Deteccion de suelo")]
    [SerializeField] private Transform checkSuelo;
    [SerializeField] private float radioSuelo = 0.15f;
    [SerializeField] private LayerMask capaSuelo;

    [Header("Collider agachado")]
    [SerializeField] private CapsuleCollider2D colliderPrincipal;
    [SerializeField] private Vector2 tamanioParado = new Vector2(0.8f, 1.6f);
    [SerializeField] private Vector2 offsetParado = new Vector2(0f, 0f);
    [SerializeField] private Vector2 tamanioAgachado = new Vector2(0.8f, 0.9f);
    [SerializeField] private Vector2 offsetAgachado = new Vector2(0f, -0.35f);

    [Header("Visual")]
    [Tooltip("Tamanio base de Diego en pantalla. 1=normal, 1.5=mas grande, 2=mucho mas grande.")]
    [SerializeField] private float escalaBase = 1.5f;
    [SerializeField] private float escalaYAgachado = 0.65f;

    private Rigidbody2D rb;
    private Animator anim;
    private float movimientoX;

    public bool IsGrounded { get; private set; }
    public bool IsCrouching { get; private set; }
    public bool IsFacingRight { get; private set; } = true;
    public bool PuedeActuar { get; set; } = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Bloquea input si el juego no esta en Playing (pausa, GameOver, Victoria)
        bool juegoActivo = GameManager.Instance == null || GameManager.Instance.IsPlaying;

        if (!PuedeActuar || !juegoActivo)
        {
            movimientoX = 0;
            AplicarScaleVisual();
            if (anim != null) anim.SetFloat("velocidadAbsoluta", 0f);
            return;
        }

        // Input unificado ADITIVO: teclado siempre lee; joystick suma solo si esta activo.
        // El joystick pisa al teclado solo cuando esta siendo usado (abs > 0.01), para no
        // bloquear WASD/flechas cuando el jugador tiene teclado conectado.
        float teclado = Input.GetAxisRaw("Horizontal");
        float joystick = MobileInput.Activo ? MobileInput.Instance.Horizontal : 0f;
        movimientoX = Mathf.Abs(joystick) > 0.01f ? joystick : teclado;

        bool quiereAgacharse = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        if (MobileInput.Activo) quiereAgacharse = quiereAgacharse || MobileInput.Instance.Agachado;
        SetAgachado(quiereAgacharse);

        // Salto con Espacio o W (o boton tactil)
        bool quiereSaltar = Input.GetKeyDown(KeyCode.Space)
                         || Input.GetKeyDown(KeyCode.W)
                         || Input.GetKeyDown(KeyCode.UpArrow)
                         || (MobileInput.Activo && MobileInput.Instance.SaltoDown);
        if (quiereSaltar && IsGrounded && !IsCrouching)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySalto();
        }

        if (movimientoX > 0.01f) IsFacingRight = true;
        else if (movimientoX < -0.01f) IsFacingRight = false;

        AplicarScaleVisual();

        anim.SetFloat("velocidadAbsoluta", Mathf.Abs(movimientoX));
        anim.SetBool("isGrounded", IsGrounded);
        anim.SetBool("isCrouching", IsCrouching);
    }

    void FixedUpdate()
    {
        bool wasGrounded = IsGrounded;
        if (checkSuelo != null)
            IsGrounded = Physics2D.OverlapCircle(checkSuelo.position, radioSuelo, capaSuelo);

        // Detectar aterrizaje y spawnear polvo en los pies
        if (!wasGrounded && IsGrounded && checkSuelo != null)
        {
            DustBurst.Spawn(checkSuelo.position, new Color(0.84f, 0.75f, 0.59f, 1f));
        }

        float vel = IsCrouching ? velocidadAgachado : velocidad;
        rb.linearVelocity = new Vector2(movimientoX * vel, rb.linearVelocity.y);
    }

    private void AplicarScaleVisual()
    {
        float sx = (IsFacingRight ? 1f : -1f) * escalaBase;
        float sy = (IsCrouching ? escalaYAgachado : 1f) * escalaBase;
        transform.localScale = new Vector3(sx, sy, 1f);
    }

    private void SetAgachado(bool agachado)
    {
        if (agachado == IsCrouching) return;
        IsCrouching = agachado;
        if (colliderPrincipal != null)
        {
            colliderPrincipal.size = agachado ? tamanioAgachado : tamanioParado;
            colliderPrincipal.offset = agachado ? offsetAgachado : offsetParado;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (checkSuelo != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(checkSuelo.position, radioSuelo);
        }
    }
}
