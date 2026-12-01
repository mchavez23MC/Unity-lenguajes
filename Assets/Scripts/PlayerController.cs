using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float speed = 5f;
    public float jumpForce = 7f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public Animator animator;
    private bool hasJumped;
    private Rigidbody2D rb;
    private float moveInput;
    private static readonly Vector2 GroundCheckSize = new Vector2(0.6f, 0.1f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManage.Instance != null && GameManage.Instance.IsGameOver) return;
        moveInput = Input.GetAxis("Horizontal");

        bool isGrounded = (!hasJumped || rb.linearVelocity.y <= 0f)
            && Physics2D.OverlapBox(groundCheck.position, GroundCheckSize, 0f, groundLayer) != null;

        if (isGrounded)
        {
            hasJumped = Input.GetButtonDown("Jump");
            if (hasJumped)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                if (SoundManager.Instance != null) SoundManager.Instance.PlayJump();
            }
        }

        animator.SetBool("isJumping", hasJumped || !isGrounded);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }
}
