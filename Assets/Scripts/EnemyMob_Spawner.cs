using UnityEngine;

public class EnemyMob_Spawner : MonoBehaviour
{
    public Transform spawnPoint;
    public float horizontalSpawnRange = 4f;
    public float spawnInterval = 1f;

    private float spawnTimer = 0f;


    void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            float randomX = Random.Range(-horizontalSpawnRange,horizontalSpawnRange);
            Vector3 spawnPosition = spawnPoint.position + new Vector3(randomX, 0, 0);
            
            EnemyMobPool.Instance.GetEnemy(spawnPosition,Quaternion.Euler(0f, 180f, 0f));

            spawnTimer = 0f;
        }

        
    }

}