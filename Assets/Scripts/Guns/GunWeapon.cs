using UnityEngine;

public class GunWeapon
{
    public string name;
    public int maxBullets = 10;
    protected int bulletSpray = 10;

    public virtual void Shoot () //method
    {
        //functionality
        Debug.Log("Weapon Fired!");
    }

    public virtual void Reload ()
    {
        Debug.Log("Weapon Reloaded!");
    }

    public virtual void DropWeapon ()
    {
        Debug.Log("Weapon Dropped!");
    }

    //CONSTRUCTORS
    public GunWeapon ()
    {
        this.name = "Phantom";
        this.maxBullets = 40;
    }
    public GunWeapon(string gunName, int maxGunBullets)
    {
        this.name = gunName;
        this.maxBullets = maxGunBullets;
    }
}
