using UnityEngine;

public class Sword : Weapon
{
    public Sword(string name, string type, int minDamage, int maxDamage)
    {
        weaponName = name;
        weaponType = type;
        weaponMinDamage = minDamage;
        weaponMaxDamage = maxDamage;
    }
    public override void Use()
    {
        Debug.Log("Used " + weaponName + "!");
    }
}
