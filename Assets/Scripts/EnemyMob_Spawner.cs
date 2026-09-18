using UnityEngine;

public class EnemyMob_Spawner : MonoBehaviour
{
    public Transform spawnPoint;
    public float horizontalSpawnRange = 4f;
    public float spawnInterval = 0.34f;

    [SerializeField] private float difficultyDecrease = 0.01f;
    [SerializeField] private float minimumSpawnInterval = 0.22f;

    private float spawnTimer = 0f;


    private void Start()
    {
        // Get the saved streak
        int streakCount = PlayerPrefs.GetInt("StreakCount", 0);

        // Reduce spawn interval based on streak
        spawnInterval = Mathf.Max(minimumSpawnInterval,spawnInterval - (streakCount * difficultyDecrease));

        Debug.Log("Current Streak: " + streakCount);
        Debug.Log("Enemy Spawn Interval: " + spawnInterval);
    }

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