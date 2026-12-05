using UnityEngine;

public class DisableDoubleJump : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<PlayerMovement2D>().ToggleDoubleJump(false);
        }
    }
}
