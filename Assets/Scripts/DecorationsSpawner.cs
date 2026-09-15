using UnityEngine;

public class DecorationSpawner : MonoBehaviour
{
    [Header("Decoration Prefabs")]
    public GameObject[] decorations;

    [Header("Spawn Settings")]
    public int decorationCount = 20;

    public float minX = -8f;
    public float maxX = 8f;

    public float minZ = 0f;
    public float maxZ = 50f;


    [Header("Random Rotation")]
    public bool randomRotation = true;


    [Header("Random Scale")]
    public bool randomScale = false;
    public float minScale = 0.8f;
    public float maxScale = 1.2f;


    [Header("Parent")]
    public Transform decorationParent;

    private void Start()
    {
        SpawnDecorations();
    }

    public void SpawnDecorations()
    {
        if (decorations == null || decorations.Length == 0)
        {
            Debug.LogWarning("No decoration prefabs assigned!");
            return;
        }

        for (int i = 0; i < decorationCount; i++)
        {
            SpawnDecoration();
        }
    }

    private void SpawnDecoration()
    {
        // Random position inside the defined area
        float randomX = Random.Range(minX, maxX);
        float randomZ = Random.Range(minZ, maxZ);

        Vector3 spawnPosition = new Vector3(randomX,transform.position.y,randomZ);

        // Random decoration
        int randomIndex = Random.Range(0, decorations.Length);

        GameObject decoration = Instantiate(decorations[randomIndex],spawnPosition,Quaternion.identity,decorationParent);

        // Random Y rotation
        if (randomRotation)
        {
            float randomY = Random.Range(0f, 360f);

            decoration.transform.rotation = Quaternion.Euler(0f,randomY,0f);
        }

        // Random scale
        if (randomScale)
        {
            float scale = Random.Range(minScale, maxScale);

            decoration.transform.localScale = Vector3.one * scale;
        }
    }
}