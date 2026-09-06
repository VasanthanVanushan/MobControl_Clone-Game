using UnityEngine;

public class MultiplierGateSpawner : MonoBehaviour
{
    [Header("Gate")]
    public GameObject multiplierGatePrefab;
    public Transform gateParent;

    [Header("Rows")]
    public int numberOfRows = 2;

    [Header("Position")]
    public float startingZ = 10f;

    public float minGap = 8f;
    public float maxGap = 15f;

    [Header("Two Gate Positions")]
    public float leftX = -3f;
    public float rightX = 3f;

    [Header("Single Gate")]
    public float singleGateMinX = -3f;
    public float singleGateMaxX = 3f;

    [Header("Multiplier")]
    public int minMultiplier = 2;
    public int maxMultiplier = 4;

    [Header("Continuous Spawning")]
    public float spawnAheadDistance = 70f;

    private void Start()
    {
        SpawnGateRows();
    }

    private void SpawnGateRows()
    {
        float currentZ = startingZ;

        for (int i = 0; i < numberOfRows; i++)
        {
            currentZ += Random.Range(minGap, maxGap);

            // 1 or 2 gates
            int gateCount = Random.Range(1, 3);

            if (gateCount == 1)
            {
                SpawnSingleGate(currentZ);
            }
            else
            {
                SpawnDoubleGate(currentZ);
            }
        }

        for (int i = 0; i < numberOfRows; i++)
        {
            spawnAheadDistance += Random.Range(minGap, maxGap);

            // 1 or 2 gates
            int gateCount = Random.Range(1, 3);

            if (gateCount == 1)
            {
                SpawnSingleGate(spawnAheadDistance);
            }
            else
            {
                SpawnDoubleGate(spawnAheadDistance);
            }
        }
    }

    private void SpawnSingleGate(float zPosition)
    {
        float randomX = Random.Range(singleGateMinX, singleGateMaxX);

        Vector3 position = new Vector3(randomX, transform.position.y, zPosition);

        CreateGate(position);
    }

    private void SpawnDoubleGate(float zPosition)
    {
        Vector3 leftPosition = new Vector3(leftX, transform.position.y, zPosition);

        Vector3 rightPosition = new Vector3(rightX, transform.position.y, zPosition);

        CreateGate(leftPosition);
        CreateGate(rightPosition);
    }

    private void CreateGate(Vector3 position)
    {
        GameObject gate = Instantiate(multiplierGatePrefab,position,Quaternion.identity,gateParent);

        Mob_MultiplierGate gateScript = gate.GetComponent<Mob_MultiplierGate>();

        if (gateScript != null)
        {
            int randomMultiplier =Random.Range(minMultiplier, maxMultiplier + 1);

            gateScript.SetMultiplier(randomMultiplier);
        }
    }
}