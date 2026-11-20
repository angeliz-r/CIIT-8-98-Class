using UnityEngine;

public class BulletLogic : MonoBehaviour
{
    public float speed = 150f;
    public float lifetime = 5f; 

    void Start()
    {
        // Set constant velocity along local forward direction (Blue Z-axis)
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;

        // Clean up the bullet
        Destroy(this.gameObject, lifetime);
    }
}
