using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 6f;      // velocidad constante hacia la derecha
    public float jumpForce = 7f;      // fuerza de salto

    [Header("Sonidos")]
    public AudioClip jumpSound;

    [Header("Puntos")]
    public int puntos = 0;

    private Rigidbody2D rb;
    private AudioSource audioSource;
    private bool isGrounded = true;
    private SpriteRenderer sr;
    private Collider2D col;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        audioSource = GetComponent<AudioSource>();
        sr = GetComponent<SpriteRenderer>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Evitar que el cuerpo rote por la física
        rb.freezeRotation = true;

        // Crear/Asignar material 2D con fricción 0 para evitar "pegarse" a paredes
        PhysicsMaterial2D zeroMat = new PhysicsMaterial2D("SinFriccion_Runtime");
        zeroMat.friction = 0f;
        zeroMat.bounciness = 0f;
        col.sharedMaterial = zeroMat;

        // Mirar hacia la derecha por defecto (runner)
        if (sr != null) sr.flipX = false;
    }

    void Update()
    {
        // --- Salto (solo control de input aquí) ---
        if ((Input.GetMouseButtonDown(0))
            && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isGrounded = false;
            if (jumpSound != null) audioSource.PlayOneShot(jumpSound);
        }
    }

    void FixedUpdate()
    {
        // --- Movimiento horizontal CONSTANTE aplicado en FixedUpdate para física estable ---
        rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
    }

    public void AddPoints(int amount)
    {
        puntos += amount;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Si choca por abajo, consideramos suelo
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                break;
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // Asegura que si el contacto se mantiene seguimos sabiendo que está en suelo
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }
}
