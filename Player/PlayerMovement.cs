using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 9f;
    [SerializeField] private float jumpForce = 13f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private float horizontal;
    private bool isGrounded;
    private Animator anim;
    private PlayerHealth health;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        health = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (health.IsHurting)
        {
            // Optional: Force horizontal to 0 so animations stop trying to walk
            horizontal = 0;
            return;
        }

        horizontal = Input.GetAxisRaw("Horizontal");
        bool isShiftPressed = Input.GetKey(KeyCode.LeftShift);

        bool isMoving = horizontal != 0;

        HandleSpeed(isMoving, isShiftPressed);

        FlipPlayer();

        HandleJump();
        
        UpdateAnimations(isMoving, isShiftPressed, isGrounded);
    }

    private void UpdateAnimations(bool isMoving, bool isShiftPressed, bool isGrounded)
    {
        if (anim == null) return;

        anim.SetBool("isWalking", isMoving && !isShiftPressed);
        anim.SetBool("isRunning", isMoving && isShiftPressed);
        anim.SetBool("isGrounded", isGrounded);
    }

    public bool isIdle()
    {
        return isGrounded && horizontal == 0;
    }

    private void FlipPlayer()
    {
        if (horizontal != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(horizontal), 1, 1);
        }
    }

    private void HandleSpeed(bool isMoving, bool isShiftPressed)
    {
        if (isMoving && isShiftPressed)
        {
            speed = 10f;
        }
        else
        {
            speed = 5f;
        }
    }

    void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            StartCoroutine(JumpWithAnticipation());
        }
    }

    private System.Collections.IEnumerator JumpWithAnticipation()
    {
        anim.SetTrigger("jump");

        yield return new WaitForSeconds(0.1f);

        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
    }

    private void FixedUpdate()
    {
        if (health.IsHurting) return;

        rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }
}