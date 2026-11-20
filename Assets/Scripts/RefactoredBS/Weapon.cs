using UnityEngine;

public class Weapon
{
    public string weaponName = "Weapon";
    public string weaponType = "Generic";
    public int weaponMinDamage = 0;
    public int weaponMaxDamage = 0;

    public Weapon()
    {
        weaponName = "Weapon";
        weaponType = "Generic";
        weaponMinDamage = 1;
        weaponMaxDamage = 10;
    }

    public Weapon(string name, string type, int minDamage, int maxDamage)
    {
        weaponName = name;
        weaponType = type;
        weaponMinDamage = minDamage;
        weaponMaxDamage = maxDamage;
    }

    public virtual float DamageCalculation()
    {
        float totalDamage = Random.Range(weaponMinDamage, weaponMaxDamage);
        Debug.Log("Dealt " + totalDamage.ToString() + "damage!");
        return totalDamage;
    }

    public virtual void Use()
    {
        Debug.Log("Used " + weaponName);
    }

}
