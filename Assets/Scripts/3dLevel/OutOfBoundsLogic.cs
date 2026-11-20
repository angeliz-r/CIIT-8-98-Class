using UnityEngine;

public class OutOfBoundsLogic : MonoBehaviour
{
    public PlayerStats3D playerStats;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            int damageAmount = collision.gameObject.GetComponent<DamageComponent3D>().damageAmount;
            playerStats.DamagePlayer(damageAmount);
            Destroy(collision.gameObject);
        }
    }

}
