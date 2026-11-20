using UnityEngine;

public class Axe : Weapon
{
    public float bleed = 1.6f;

    public Axe (string name, string type, int minDamage, int maxDamage)
    {
        weaponName = name;
        weaponType = type;
        weaponMinDamage = minDamage;
        weaponMaxDamage = maxDamage;
    }
    public override float DamageCalculation()
    {
        float totalDamage = Random.Range(weaponMinDamage, weaponMaxDamage) * bleed;
        Debug.Log("Dealt " + totalDamage.ToString() + " damage!");
        return totalDamage;
    }

    public override void Use()
    {
        Debug.Log("Used " + weaponName + " with bleeding damage of " + bleed.ToString());
    }
}
