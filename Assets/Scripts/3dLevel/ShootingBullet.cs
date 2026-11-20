using System.Threading;
using UnityEngine;

public class ShootingBullet : MonoBehaviour
{
    private PlayerStats3D playerStats;
    public GameObject bullet;
    public Transform bulletSource;
    public float spawnInterval = 1f;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerStats = GetComponent<PlayerStats3D>();
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (playerStats.IsAlive())
        {
            if (timer <= 0f)
            {
                Instantiate(bullet, bulletSource.position, bulletSource.rotation);
                timer = spawnInterval;
            }
        }
    }
}
