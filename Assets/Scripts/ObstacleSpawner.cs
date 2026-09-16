using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacle Prefabs")]
    public GameObject[] obstaclePrefabs;

    [Header("Obstacle Areas")]
    public float firstAreaStart = 0f;
    public float firstAreaEnd = 50f;

    public float secondAreaStart = 60f;
    public float secondAreaEnd = 110f;

    [Header("Obstacles Per Area")]
    public int obstaclesPerArea = 3;

    [Header("Position")]
    public float minX = -6f;
    public float maxX = 6f;

    [Header("Minimum Distance From Previous")]
    public float minDistanceX = 3f;
    public float minDistanceZ = 8f;

    private void Start()
    {
        SpawnObstacles();
    }

    private void SpawnObstacles()
    {
        SpawnObstaclesInArea(firstAreaStart, firstAreaEnd);
        SpawnObstaclesInArea(secondAreaStart, secondAreaEnd);
    }

    private void SpawnObstaclesInArea(float areaStart, float areaEnd)
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
        {
            Debug.LogWarning("No obstacle prefabs assigned!");
            return;
        }

        float previousX = 0f;
        float previousZ = areaStart;

        for (int i = 0; i < obstaclesPerArea; i++)
        {
            float randomX;

            // First obstacle can spawn anywhere
            if (i == 0)
            {
                randomX = Random.Range(minX, maxX);
            }
            else
            {
                // Choose a position at least minDistanceX
                // away from the previous obstacle
                float minXPosition = previousX + minDistanceX;
                float maxXPosition = previousX - minDistanceX;

                bool canSpawnRight = minXPosition <= maxX;
                bool canSpawnLeft = maxXPosition >= minX;

                if (canSpawnRight && canSpawnLeft)
                {
                    if (Random.value > 0.5f)
                    {
                        randomX = Random.Range(
                            minXPosition,
                            maxX
                        );
                    }
                    else
                    {
                        randomX = Random.Range(
                            minX,
                            maxXPosition
                        );
                    }
                }
                else if (canSpawnRight)
                {
                    randomX = Random.Range(
                        minXPosition,
                        maxX
                    );
                }
                else if (canSpawnLeft)
                {
                    randomX = Random.Range(
                        minX,
                        maxXPosition
                    );
                }
                else
                {
                    Debug.LogWarning(
                        "Not enough X space for another obstacle."
                    );

                    return;
                }
            }

            // Next obstacle must be at least this far forward
            float minimumZ = previousZ + minDistanceZ;

            if (minimumZ > areaEnd)
            {
                Debug.LogWarning(
                    "Not enough Z space for all obstacles."
                );

                return;
            }

            float randomZ = Random.Range(
                minimumZ,
                areaEnd
            );

            int randomIndex = Random.Range(
                0,
                obstaclePrefabs.Length
            );

            GameObject selectedObstacle =
                obstaclePrefabs[randomIndex];

            Vector3 spawnPosition = new Vector3(
                randomX,
                transform.position.y,
                randomZ
            );

            Instantiate(
                selectedObstacle,
                spawnPosition,
                Quaternion.identity,
                transform
            );

            // Remember this obstacle
            previousX = randomX;
            previousZ = randomZ;
        }
    }
}