using UnityEngine;

/// <summary>
/// Ataque direccional de Diego: campanazo en la direccion a la que mira.
/// Reproduce la animacion de ataque del Animator y aplica feedback visual.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerAttack : MonoBehaviour
{
    [Header("Configuracion de ataque")]
    [SerializeField] private int danio = 1;
    [SerializeField] private float cooldown = 0.35f;
    [SerializeField] private float duracionHitbox = 0.15f;

    [Header("Hitbox")]
    [SerializeField] private GameObject hitboxPrefab;
    [SerializeField] private Transform puntoAtaque;
    [SerializeField] private float distanciaAtaque = 1.2f;
    [SerializeField] private Vector2 tamanioHitbox = new Vector2(1.8f, 1.2f);

    [Header("Modificaciones al agacharse")]
    [SerializeField] private float yOffsetAgachado = -0.4f;
    [SerializeField] private Vector2 tamanioHitboxAgachado = new Vector2(1.8f, 0.7f);

    [Header("Feedback visual")]
    [SerializeField] private float pulsoEscala = 1.15f;
    [SerializeField] private float pulsoDuracion = 0.1f;
    [SerializeField] private SpriteRenderer flashSprite;
    [SerializeField] private Color colorFlash = new Color(1f, 1f, 0.6f, 1f);

    [Header("Visual / audio")]
    [SerializeField] private AudioClip sfxCampanazo;

    [Header("Shockwave VFX")]
    [SerializeField] private Sprite[] shockwaveFrames;
    [SerializeField] private Color colorShockwave = new Color(1f, 0.878f, 0.4f, 1f);
    [SerializeField] private float shockwaveOffsetX = 0.3f;

    private PlayerController controller;
    private Animator anim;
    private AudioSource audioSource;
    private float ultimoAtaque = -999f;
    private bool pulsando;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        if (flashSprite == null) flashSprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!controller.PuedeActuar) return;

        // Click izquierdo: ignorar si el puntero esta sobre un elemento de UI (evita que un
        // tap sobre el boton "Pausa" o similar dispare el campanazo).
        bool clickValido = Input.GetMouseButtonDown(0)
            && !(UnityEngine.EventSystems.EventSystem.current != null
                 && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject());

        // En modo tactil ignoramos el click del mouse por completo (el boton "Atacar" lo
        // dispara via MobileInput y el click puede venir de un touch residual).
        if (MobileInput.Activo) clickValido = false;

        bool quiereAtacar = Input.GetKeyDown(KeyCode.J)
                          || clickValido
                          || (MobileInput.Activo && MobileInput.Instance.AtaqueDown);

        if (quiereAtacar && Time.time - ultimoAtaque >= cooldown)
        {
            Atacar();
            ultimoAtaque = Time.time;
        }
    }

    private void Atacar()
    {
        if (anim != null) anim.SetTrigger("Attack");
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayCampanazo();
        else if (audioSource != null && sfxCampanazo != null)
            audioSource.PlayOneShot(sfxCampanazo);

        if (hitboxPrefab == null || puntoAtaque == null)
        {
            Debug.LogWarning("[PlayerAttack] Falta hitboxPrefab o puntoAtaque en el inspector.");
            return;
        }

        float dirX = controller.IsFacingRight ? 1f : -1f;
        Vector3 pos = puntoAtaque.position;
        pos.x = transform.position.x + distanciaAtaque * dirX;
        if (controller.IsCrouching) pos.y += yOffsetAgachado;

        Vector2 tam = controller.IsCrouching ? tamanioHitboxAgachado : tamanioHitbox;

        GameObject hb = Instantiate(hitboxPrefab, pos, Quaternion.identity);
        AttackHitbox hitbox = hb.GetComponent<AttackHitbox>();
        if (hitbox != null) hitbox.Configurar(danio, tam, duracionHitbox);

        if (shockwaveFrames != null && shockwaveFrames.Length > 0)
        {
            Vector3 shockPos = pos + new Vector3(shockwaveOffsetX * dirX, 0f, 0f);
            ShockwaveVFX.Spawn(shockwaveFrames, shockPos, colorShockwave);
        }

        if (!pulsando) StartCoroutine(PulsoVisual());
    }

    private System.Collections.IEnumerator PulsoVisual()
    {
        pulsando = true;
        Color original = flashSprite != null ? flashSprite.color : Color.white;
        if (flashSprite != null) flashSprite.color = colorFlash;

        yield return new WaitForSeconds(pulsoDuracion);

        if (flashSprite != null) flashSprite.color = original;
        pulsando = false;
    }
}
