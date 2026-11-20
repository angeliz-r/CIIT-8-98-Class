using UnityEditor.SceneManagement;
using UnityEngine;

public class WeaponSim : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GunWeapon Bulldog = new GunWeapon("Bulldog", 20);
        Bulldog.Shoot();
        Vandal vandalGun = new Vandal();
        vandalGun.Shoot();
    }
}
