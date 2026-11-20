using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Tracking Target")]
    [SerializeField] private Transform target; 

    [Header("Camera Setting")]
    [SerializeField] private float smoothTime = 0.3f;
    [SerializeField] private Vector3 offset = new Vector3(0, 0, 1); 
    [SerializeField] private float lookAheadDistance = 2f;

    private Vector3 velocity = Vector3.zero;
    private Vector2 moveInput = Vector2.zero;

    // 1. Hook this up to your Player Input component's "Move" event
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        if (target == null) return;

        // Calculate a target position
        Vector3 targetPosition = target.position + offset;
        targetPosition.x += moveInput.x * lookAheadDistance;
        targetPosition.y += moveInput.y * lookAheadDistance;

        // Keep the camera's original Z depth
        targetPosition.z = transform.position.z;

        // slide the camera to player
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}
