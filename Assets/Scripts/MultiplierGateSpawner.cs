using UnityEngine;

public class MultiplierGateSpawner : MonoBehaviour
{
    [Header("Gate")]
    public GameObject multiplierGatePrefab;
    public Transform gateParent;

    [Header("Rows")]
    public int numberOfRows = 2;

    [Header("Position")]
    public float startingZ = 1f;

    public float minGap = 3f;
    public float maxGap = 8f;

    [Header("Two Gate Positions")]
    public float leftX = -2f;
    public float rightX = 2f;

    [Header("Single Gate")]
    public float singleGateMinX = -2f;
    public float singleGateMaxX = 2f;

    [Header("Multiplier")]
    public int minMultiplier = 2;
    public int maxMultiplier = 4;

    [Header("Continuous Spawning")]
    public float spawnAheadDistance = 65f;
    private bool fourXUsed = false;

    private void Start()
    {
        SpawnGateRows();
    }

    private void SpawnGateRows()
    {
        float currentZ = startingZ;

        // Reset 4x tracking for this group
        fourXUsed = false;

        // First group
        SpawnRowGroup(ref currentZ);

        // Reset 4x tracking for the next group
        fourXUsed = false;

        // Second group
        float nextZ = spawnAheadDistance;
        SpawnRowGroup(ref nextZ);

        // Save the new position for future spawning
        spawnAheadDistance = nextZ;
    }

    private void SpawnRowGroup(ref float currentZ)
    {
        bool previousRowWasDouble = false;

        for (int i = 0; i < numberOfRows; i++)
        {
            currentZ += Random.Range(minGap, maxGap);

            int gateCount;

            // Prevent 2 gates in consecutive rows
            if (previousRowWasDouble)
            {
                gateCount = 1;
            }
            else
            {
                gateCount = Random.Range(1, 3);
            }

            if (gateCount == 1)
            {
                SpawnSingleGate(currentZ);
                previousRowWasDouble = false;
            }
            else
            {
                SpawnDoubleGate(currentZ);
                previousRowWasDouble = true;
            }
        }
    }

    private void SpawnSingleGate(float zPosition)
    {
        float randomX = Random.Range(singleGateMinX, singleGateMaxX);

        Vector3 position = new Vector3(
            randomX,
            transform.position.y,
            zPosition
        );

        CreateGate(position);
    }

    private void SpawnDoubleGate(float zPosition)
    {
        Vector3 leftPosition = new Vector3(leftX,transform.position.y,zPosition);

        Vector3 rightPosition = new Vector3(rightX,transform.position.y,zPosition);

        CreateGate(leftPosition);
        CreateGate(rightPosition);
    }

    private void CreateGate(Vector3 position)
    {
        GameObject gate = Instantiate(multiplierGatePrefab,position,Quaternion.identity,gateParent);

        Mob_MultiplierGate gateScript = gate.GetComponent<Mob_MultiplierGate>();

        if (gateScript != null)
        {
            int randomMultiplier;

            // If 4x has already been used in this group,
            // only generate 2x or 3x.
            if (fourXUsed)
            {
                randomMultiplier = Random.Range(minMultiplier, maxMultiplier);
            }
            else
            {
                randomMultiplier = Random.Range(minMultiplier,maxMultiplier + 1);
            }

            if (randomMultiplier == 4)
            {
                fourXUsed = true;
            }

            gateScript.SetMultiplier(randomMultiplier);
        }
    }
}