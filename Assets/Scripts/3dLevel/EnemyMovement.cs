using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 10f;

    void Update()
    {
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
    }
}
