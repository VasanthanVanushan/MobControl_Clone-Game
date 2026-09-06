using UnityEngine;
using TMPro;

public class EnemyBase : MonoBehaviour
{
    public int baseValue = 100;

    private int currentValue;
    public GameObject explosionEffect;

    private void Start()
    {
        currentValue = baseValue;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Mob"))
            return;

        // One mob reached the base
        currentValue--;

        
        // Remove the mob after it reaches the base
        Destroy(other.gameObject);

        // Check if base should be destroyed
        if (currentValue <= 0)
        {
            DestroyBase();
        }
    }

    

    private void DestroyBase()
    {
        GameManager.Instance.allowSpawning = false;

        GameManager.Instance.baseDestroyed();

        if (CompareTag("MainBase"))
        {
            GameManager.Instance.MainBaseDestroyed();
        }

        Instantiate(explosionEffect, transform.position, Quaternion.identity);

        Destroy(transform.root.gameObject);
    }
}