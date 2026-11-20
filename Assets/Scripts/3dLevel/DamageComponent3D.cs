using NUnit.Framework.Internal;
using UnityEngine;

public class DamageComponent3D : MonoBehaviour
{
    public int damageAmount = 1;
    public string damageTarget = "Player";

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag(damageTarget))
        {
            switch (damageTarget)
            {
                case "Player":
                    collision.gameObject.GetComponent<PlayerStats3D>().DamagePlayer(damageAmount);
                break;
                case "Enemy":
                    collision.gameObject.GetComponent<HealthComponent>().DamageEntity(damageAmount);
                break;
            }

            Destroy(this.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(damageTarget))
        {
            switch (damageTarget)
            {
                case "Player":
                    collision.gameObject.GetComponent<PlayerStats3D>().DamagePlayer(damageAmount);
                    break;
                case "Enemy":
                    collision.gameObject.GetComponent<HealthComponent>().DamageEntity(damageAmount);
                    break;
            }

            Destroy(this.gameObject);
        }
    }
}
