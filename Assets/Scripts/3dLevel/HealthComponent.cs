using JetBrains.Annotations;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    public float currentHP = 0;
    public float maxHP = 30;

    private void Start()
    {
        currentHP = maxHP;
    }
    public void DamageEntity(int damage)
    {
        currentHP = currentHP - damage;
        CheckIfDead();
    }

    public void CheckIfDead ()
    {
        if (currentHP <= 0) 
        {
            Destroy(this.gameObject); 
        }
    }
}
