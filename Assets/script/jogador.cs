using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Morte")]
    public Transform spawnPoint;
    public float respawnTime = 1.5f;
    private bool isDead = false;

    [Header("Movimento")]
    public float speed = 5f;
    public float jumpForce = 7f;

    [Header("Wall Jump")]
    public bool isTouchingWall;
    public bool isWallJumping;

    public float wallJumpForceX = 8f;
    public float wallJumpForceY = 10f;

    public float wallSlideSpeed = 2f;

    [Header("Checks")]
    public Transform groundCheck;
    public Transform wallCheck;

    public float checkRadius = 0.2f;

    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;

    private float moveInput;

    private bool isGrounded;
    private bool facingRight;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // se morreu, não faz mais nada
        if (isDead) return;

        VerificarChao();
        VerificarParede();

        Movimento();
        Pulo();
        WallSlide();
        WallJump();

        Animacoes();
    }

    void VerificarChao()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            checkRadius,
            groundLayer
        );
    }

    void VerificarParede()
    {
        isTouchingWall = Physics2D.OverlapCircle(
            wallCheck.position,
            checkRadius,
            groundLayer
        );
    }

    void Movimento()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        rb.linearVelocity = new Vector2(
            moveInput * speed,
            rb.linearVelocity.y
        );

        // virar personagem
        if (moveInput > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
            facingRight = true;
        }
        else if (moveInput < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            facingRight = false;
        }
    }

    void Pulo()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
        }
    }

    void WallSlide()
    {
        if (isTouchingWall && !isGrounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                -wallSlideSpeed
            );
        }
    }

    void WallJump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame
            && isTouchingWall
            && !isGrounded)
        {
            isWallJumping = true;
        }

        if (isWallJumping)
        {
            if (facingRight)
            {
                rb.linearVelocity = new Vector2(
                    -wallJumpForceX,
                    wallJumpForceY
                );
            }
            else
            {
                rb.linearVelocity = new Vector2(
                    wallJumpForceX,
                    wallJumpForceY
                );
            }

            Invoke(nameof(ResetWallJump), 0.1f);
        }
    }

    void ResetWallJump()
    {
        isWallJumping = false;
    }

    void Animacoes()
    {
        // andando
        if (moveInput != 0 && isGrounded)
        {
            anim.Play("jogador-andando");
        }

        // parado
        else if (moveInput == 0 && isGrounded)
        {
            anim.Play("jogador-idle");
        }

        // pulando
        else if (!isGrounded && !isTouchingWall)
        {
            anim.Play("jogador-pulando");
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(
                groundCheck.position,
                checkRadius
            );
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(
                wallCheck.position,
                checkRadius
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") && !isDead)
        {
            StartCoroutine(Morrer());
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !isDead)
        {
            StartCoroutine(Morrer());
        }
    }

    System.Collections.IEnumerator Morrer()
    {
        isDead = true;

        // para totalmente o player
        rb.linearVelocity = Vector2.zero;

        // toca animação de morte
        anim.Play("jogador-morte");

        // espera
        yield return new WaitForSeconds(respawnTime);

        // volta pro spawn
        transform.position = spawnPoint.position;

        isDead = false;
    }
}