using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public PlayerStats3D playerStats;
    public GameObject enemy;
    public float spawnInterval = 1f;
    public int spawnPerWave = 2;
    private float timer;
 
    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (playerStats.IsAlive())
        {
            if (timer <= 0f)
            {
                for (int i = 0; i < spawnPerWave; i++)
                {
                    Instantiate(enemy, this.transform.position, this.transform.rotation);
                }
                timer = spawnInterval;
            }
        }
    }
}
