using UnityEditor.UI;
using UnityEngine;

public class DamageComponent : MonoBehaviour
{
    public int damageAmount = 1;
    public string damageTarget = "Player";

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(damageTarget))
        {
            collision.gameObject.GetComponent<PlayerStats>().DamagePlayer(damageAmount);
        }
        Destroy(this.gameObject);

    }
}
