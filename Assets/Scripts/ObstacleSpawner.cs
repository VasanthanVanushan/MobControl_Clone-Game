using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacle Prefabs")]
    public GameObject[] obstaclePrefabs;

    [Header("Base Settings")]
    public float startZ = 0f;
    public float baseDistance = 55f;

    [Header("Obstacle Spawn Area")]
    public float safeDistanceFromBase = 15f;
    public float obstacleAreaLength = 25f;

    [Header("Position")]
    public float minX = -6f;
    public float maxX = 6f;

    [Header("Spacing")]
    public float minDistanceFromPrevious = 8f;

    [Header("Level Length")]
    public int numberOfSections = 4;

    private float lastSpawnZ;

    void Start()
    {
        SpawnObstacles();
    }

    private void SpawnObstacles()
    {
        lastSpawnZ = startZ;

        for (int i = 0; i < numberOfSections; i++)
        {
            float sectionStart = startZ + (i * baseDistance);

            float obstacleStart = sectionStart + safeDistanceFromBase;

            float obstacleEnd = obstacleStart + obstacleAreaLength;

            SpawnRandomObstacle(obstacleStart, obstacleEnd);
        }
    }

    private void SpawnRandomObstacle(float obstacleStart, float obstacleEnd)
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
        {
            Debug.LogWarning("No obstacle prefabs assigned!");
            return;
        }

        float minimumZ = Mathf.Max(obstacleStart,lastSpawnZ + minDistanceFromPrevious);

        float randomZ = Random.Range(minimumZ,obstacleEnd);

        // Random X position
        float randomX = Random.Range(minX, maxX);

        // Random obstacle prefab
        int randomIndex = Random.Range(0,obstaclePrefabs.Length);

        GameObject selectedObstacle = obstaclePrefabs[randomIndex];

        Vector3 spawnPosition = new Vector3(randomX,transform.position.y,randomZ);

        Instantiate(selectedObstacle,spawnPosition,Quaternion.identity,transform);

        lastSpawnZ = randomZ;
    }
}