using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Jumping")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float jumpHoldForce = 20f;
    [SerializeField] private float maxJumpTime = 0.3f;

    [Header("Dashing")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;

    [Header("Jump Assistance")]
    [SerializeField] private float coyoteTime = 0.15f;
    [SerializeField] private float jumpBufferTime = 0.15f;

    [Header("Wall Mechanics")]
    [SerializeField] private float wallSlideSpeed = 2f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(8f, 12f);
    [SerializeField] private float wallJumpControlTime = 0.2f;

    [Header("Wall Detection")]
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float wallCheckDistance = 0.6f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckDistance = 0.2f;


    private Rigidbody2D rb;
    private Vector2 movement;

    private bool isTouchingWall;
    private bool isWallSliding;
    private float wallJumpCounter;
    private int wallDirection;

    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    private bool isGrounded;
    private bool isJumping;
    private float jumpTime;

    private bool isDashing;
    private float nextDashTime;
    private float originalGravity;
    private float facingDirection = 1f;
    private Vector2 dashDirection;

    private bool isKnockedBack;
    private bool jumpHeld;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        originalGravity = rb.gravityScale;
    }

    private void OnEnable()
    {
        isKnockedBack = false;
        isDashing = false;
        rb.gravityScale = originalGravity;
    }

    public void Move(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        // Stop jump when button is released
        if (context.performed)
        {
            jumpBufferCounter = jumpBufferTime;
            jumpHeld = true;
        }
        else if (context.canceled)
        {
            isJumping = false;
            jumpHeld = false;
        }
    }

    public void Dash(InputAction.CallbackContext context)
    {
        // Check for dash input
        if (context.performed &&
            Time.time >= nextDashTime &&
            !isDashing)
        {
            StartCoroutine(Dash());
        }
    }

    private void Update()
    {
        CheckGround();
        CheckWall();
        WallSlide();
        WallJump();

        // Jump when grounded or within coyote time
        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f && !isDashing)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            isGrounded = false;
            isJumping = true;
            jumpTime = 0f;

            // Reset timers so the jump cannot be reused
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
        }



        // Variable jump height
        if (isJumping && jumpHeld)
        {
            if (jumpTime < maxJumpTime)
            {
                rb.linearVelocity += Vector2.up * jumpHoldForce * Time.deltaTime;
                jumpTime += Time.deltaTime;
            }
            else
            {
                isJumping = false;
            }
        }

        // Update facing direction
        if (movement.x != 0)
        {
            facingDirection = Mathf.Sign(movement.x);
        }



        // Coyote Time
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        // Jump Buffering
        if (jumpBufferCounter > 0f)
        {
            jumpBufferCounter -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        if (isKnockedBack)
            return;

        if (isDashing)
        {
            rb.linearVelocity = dashDirection * dashSpeed;
            return;
        }

        if (wallJumpCounter > 0)
        {
            wallJumpCounter -= Time.fixedDeltaTime;
            return;
        }

        // Prevent movement into the wall while sliding
        if (isWallSliding)
        {
            rb.linearVelocity = new Vector2(
                0f,
                Mathf.Max(rb.linearVelocity.y, -wallSlideSpeed)
            );

            return;
        }

        rb.linearVelocity = new Vector2(movement.x * moveSpeed, rb.linearVelocity.y);
    }

    private void CheckWall()
    {
        if (wallJumpCounter > 0)
        {
            isTouchingWall = false;
            return;
        }

        isTouchingWall = Physics2D.Raycast(wallCheck.position, Vector2.right, wallCheckDistance, groundLayer) || Physics2D.Raycast(wallCheck.position, Vector2.left, wallCheckDistance, groundLayer);

        if (Physics2D.Raycast(wallCheck.position, Vector2.right, wallCheckDistance, groundLayer))
        {
            wallDirection = 1;
        }
        else if (Physics2D.Raycast(wallCheck.position, Vector2.left, wallCheckDistance, groundLayer))
        {
            wallDirection = -1;
        }
    }


    private void CheckGround()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            groundCheck.position,
            Vector2.down,
            groundCheckDistance,
            groundLayer
        );

        isGrounded = hit.collider != null;

        Debug.DrawRay(
            groundCheck.position,
            Vector2.down * groundCheckDistance,
            isGrounded ? Color.green : Color.red
        );
    }
    private void WallSlide()
    {
        if (isTouchingWall && !isGrounded && !isDashing)
        {
            isWallSliding = true;

            // Limit falling speed
            if (rb.linearVelocity.y < -wallSlideSpeed)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, -wallSlideSpeed);
            }
        }
        else
        {
            isWallSliding = false;
        }
    }

    private void WallJump()
    {
        if (jumpBufferCounter > 0f &&
            isTouchingWall && !isGrounded && !isDashing)
        {
            // Jump away from the wall
            rb.linearVelocity = new Vector2(
                -wallDirection * wallJumpForce.x,
                wallJumpForce.y
            );

            isWallSliding = false;
            isTouchingWall = false;

            // Prevent immediate horizontal steering
            wallJumpCounter = wallJumpControlTime;

            // Reset normal jump timers
            isJumping = false;
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;

            // Prevent wall detection from immediately reactivating
            wallDirection = 0;
        }
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("ground"))
    //    {
    //        isGrounded = true;
    //        Debug.Log("im on the ground");
    //    }
    //}

    //private void OnCollisionExit2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("ground"))
    //    {
    //        isGrounded = false;
    //        Debug.Log("im not on the ground");
    //    }
    //}

    private IEnumerator Dash()
    {
        isDashing = true;
        nextDashTime = Time.time + dashCooldown;

        // Determine dash direction
        if (movement.sqrMagnitude > 0.01f)
        {
            dashDirection = new Vector2(Mathf.Sign(movement.x), 0f);
        }
        else
        {
            dashDirection = new Vector2(facingDirection, 0f);
        }

        // Disable gravity during dash
        rb.gravityScale = 0f;

        // Dash
        rb.linearVelocity = dashDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        // End dash
        rb.gravityScale = originalGravity;
        rb.linearVelocity = Vector2.zero;

        isDashing = false;
    }

    public void StartKnockback(float duration)
    {
        StopCoroutine(nameof(Knockback));
        StartCoroutine(Knockback(duration));
    }

    private IEnumerator Knockback(float duration)
    {
        isKnockedBack = true;

        yield return new WaitForSeconds(duration);

        isKnockedBack = false;
    }
}
