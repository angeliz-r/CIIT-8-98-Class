
using UnityEngine;

public class WinFlag : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            GameManager2D.Instance.WinGame();
        }
    }
}
