using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    private CharacterController controller;
    private Vector2 moveInput;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    // Called by PlayerInput using Send Messages
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
    private void Update()
    {
        // Basic world-relative movement
        Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y);
        controller.Move(moveDirection * moveSpeed * Time.deltaTime);
    }
}
