using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    private Vector2 moveInput;
    private Rigidbody2D playerRB;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    [Header("Jump")]
    public float jumpPower = 30f;
    private bool canDoubleJump = false;
    private int maxJumps = 1;
    private int jumpsRemaining = 0;
    public LayerMask groundLayer;
    public Transform groundCheck;

    private bool IsJumping = false;
    private bool IsOnGround;

    void Start()
    {
        //Get the needed components from the player's own properties
        playerRB = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        //check if sprite is walking
        CheckWalkingState();
        //check if sprite is idle
        CheckIdleState(moveInput.x);

        CheckJumpingState(jumpPower);
    }

    private void CheckIdleState (float moveInputX)
    {
        //idle if no movement
        if (moveInputX == 0 && IsGrounded())
        {
            animator.SetBool("IsWalking", false);
            animator.SetBool("IsJumping", false);
        }

    }

    private void CheckWalkingState()
    {
        //update movement
        Vector2 movement = new Vector2(moveInput.x, 0);
        playerRB.linearVelocity = new Vector2(movement.x * moveSpeed, playerRB.linearVelocity.y);

        //flip sprite
        Flip(moveInput.x);
    }

    private void CheckJumpingState(float jumpPower)
    {
        //check if jump can be performed
        if (IsJumping && IsGrounded() && jumpsRemaining > 0)
        {
            playerRB.linearVelocity = new Vector2(playerRB.linearVelocity.x, jumpPower);

            //animator settings
            animator.SetBool("IsJumping", true);
            animator.SetBool("IsWalking", false);

            //sfx
            AudioManager.Instance.PlaySFX("jump");
            --jumpsRemaining;
            IsJumping = false;
        }
        else if (IsJumping && jumpsRemaining > 0)
        {
            playerRB.linearVelocity = new Vector2(playerRB.linearVelocity.x, jumpPower);

            //animator settings
            animator.SetBool("IsJumping", true);
            animator.SetBool("IsWalking", false);

            //sfx
            AudioManager.Instance.PlaySFX("jump");
            --jumpsRemaining;
            IsJumping = false;
        }
        else if (IsGrounded() && playerRB.linearVelocity.y <= 0.01f)
        {
            jumpsRemaining = maxJumps;
        }
    }

    private void Flip(float moveInputX)
    {
        
        if (moveInputX > 0)
        {
            spriteRenderer.flipX = false;
            animator.SetBool("IsWalking", true);
        }
        else
        {
            spriteRenderer.flipX = true;
            animator.SetBool("IsWalking", true);
        }
     }

    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, 0.1f, groundLayer);
        IsOnGround = hit.collider != null;
        return IsOnGround;
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            IsJumping = true;
        }

    }

    public void ToggleDoubleJump (bool status)
    {
        canDoubleJump = status;
        if (canDoubleJump)
            maxJumps = 2;
        else
            maxJumps = 1;
    }
}
