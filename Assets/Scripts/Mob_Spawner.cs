using UnityEngine;

public class Mob_Spawner : MonoBehaviour
{
    public GameObject mobPrefab;
    public Transform spawnPoint;
    public float spawnInterval = 1f;
    private float spawnTimer = 0f;


    void Update()
    {
        spawnTimer += Time.deltaTime;
    }


    public void SpawnMob()
    {
        if (spawnTimer >= spawnInterval)
        {
            Instantiate(mobPrefab, spawnPoint.position, Quaternion.identity);

            spawnTimer = 0f;
        }
    }
}