using UnityEngine;

public class PlayerMovement2DLegacy : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    private Vector2 moveInput;
    private Rigidbody2D playerRB;

    [Header("Jump")]
    public float jumpPower = 10f;
    public LayerMask groundLayer;
    public Transform groundCheck;

    private bool IsJumping = false;
    private bool IsOnGround;
    void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
    }


    // Update is called once per frame
    void Update()
    {
        Move();
        Jump();
        if (IsJumping && IsGrounded())
        {
            playerRB.linearVelocity = new Vector2(playerRB.linearVelocity.x, jumpPower);
            IsJumping = false;
        }
    }

    private void Move()
    {
        float inputX = Input.GetAxis("Horizontal"); //A & D Right arrow, left arrow
        float inputY = Input.GetAxis("Vertical"); //W & S, up and down arrow
        Vector2 movement = new Vector2(inputX, 0);
        playerRB.linearVelocity = new Vector2(inputX * moveSpeed, playerRB.linearVelocity.y);
    }
    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            IsJumping = true;
        }
    }

    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, 0.1f, groundLayer);
        IsOnGround = hit.collider != null;
        return IsOnGround;
    }
}
