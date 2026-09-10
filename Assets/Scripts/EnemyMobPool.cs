// EnemyMobPool.cs
using System.Collections.Generic;
using UnityEngine;

public class EnemyMobPool : MonoBehaviour
{
    public static EnemyMobPool Instance;

    [SerializeField] private GameObject enemyMobPrefab;
    [SerializeField] private int poolSize = 100;
    [SerializeField] private Transform enemyMobParent;

    private Queue<GameObject> enemyPool = new Queue<GameObject>();

    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject enemy = Instantiate(enemyMobPrefab, enemyMobParent);
            enemy.SetActive(false);
            enemyPool.Enqueue(enemy);
        }
    }

    public GameObject GetEnemy(Vector3 position, Quaternion rotation)
    {
        if (enemyPool.Count == 0)
        {
            GameObject enemy = Instantiate(enemyMobPrefab, enemyMobParent);
            enemyPool.Enqueue(enemy);
        }

        GameObject selectedEnemy = enemyPool.Dequeue();

        selectedEnemy.transform.SetPositionAndRotation(position, rotation);
        selectedEnemy.SetActive(true);

        return selectedEnemy;
    }

    public void ReturnEnemy(GameObject enemy)
    {
        enemy.SetActive(false);
        enemyPool.Enqueue(enemy);
    }
}