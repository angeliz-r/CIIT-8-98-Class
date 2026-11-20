using UnityEngine;

public class CollisionEvents : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("The player hit the wall");
        }

    }
}
