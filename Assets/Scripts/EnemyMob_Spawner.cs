using UnityEngine;

public class EnemyMob_Spawner : MonoBehaviour
{
    public GameObject enemyMobPrefab;
    public Transform spawnPoint;
    public float horizontalSpawnRange = 4f;
    public float spawnInterval = 1f;

    private float spawnTimer = 0f;

    public Transform enemyMobParent;


    void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            float randomX = Random.Range(-horizontalSpawnRange,horizontalSpawnRange);
            Vector3 spawnPosition = spawnPoint.position + new Vector3(randomX, 0, 0);
            
            Instantiate(enemyMobPrefab,spawnPosition,Quaternion.Euler(0, 180, 0),enemyMobParent);

            spawnTimer = 0f;
        }

        
    }

}