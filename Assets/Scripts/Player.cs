using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Фізика")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float maxFallSpeed = -8f;

    [Header("Спрайти")]
    [SerializeField] private Sprite spriteUp;    // летить вгору
    [SerializeField] private Sprite spriteDown;  // падає вниз

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private GameManager gm;
    private bool isDead = false;

    // Межі екрану у world units
    private float minY;
    private float maxY;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        gm = FindObjectOfType<GameManager>();

        // Рахуємо межі один раз
        minY = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0)).y;
        maxY = Camera.main.ViewportToWorldPoint(new Vector3(0, 1, 0)).y;
    }

    private void Update()
    {
        if (isDead) return;

        // ── Стрибок ──────────────────────────────
        bool jumped = Input.GetMouseButtonDown(0)
                   || Input.GetKeyDown(KeyCode.Space)
                   || (Input.touchCount > 0
                       && Input.GetTouch(0).phase == TouchPhase.Began);

        if (jumped)
            rb.linearVelocity = Vector2.up * jumpForce;

        // ── Обмеження швидкості падіння ──────────
        if (rb.linearVelocity.y < maxFallSpeed)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxFallSpeed);

        // ── Поворот ──────────────────────────────
        float angle = Mathf.Clamp(rb.linearVelocity.y * 5f, -90f, 30f);
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // ── Спрайт залежно від напрямку ──────────
        sr.sprite = rb.linearVelocity.y >= 0f ? spriteUp : spriteDown;

        // ── Перевірка меж екрану ─────────────────
        if (transform.position.y < minY || transform.position.y > maxY)
            Die();
    }

    private void OnCollisionEnter2D(Collision2D col) => Die();

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("ScoreZone")) Die();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic; // зупиняємо фізику
        gm.GameOver();
    }
}