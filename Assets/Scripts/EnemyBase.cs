using UnityEngine;
using TMPro;

public class EnemyBase : MonoBehaviour
{
    public int minSubBaseValue = 50;
    public int maxSubBaseValue = 100;
    public int minMainBaseValue = 100;
    public int maxMainBaseValue = 200;

    private int baseValue;

    private int currentValue;

    public TMP_Text healthText;

    private void Start()
    {
        if (CompareTag("MainBase"))
        {
            baseValue = Random.Range(minMainBaseValue, maxMainBaseValue);
        }
        else
        {
            baseValue = Random.Range(minSubBaseValue, maxSubBaseValue);
        }
        currentValue = baseValue;
        healthText.text = baseValue.ToString();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Mob"))
            return;

        // One mob reached the base
        currentValue--;

        UpdateUI(currentValue);
        
        // Remove the mob after it reaches the base
        MobPool.Instance.ReturnMob(other.gameObject);


        // Check if base should be destroyed
        if (currentValue <= 0)
        {
            DestroyBase();
        }
    }

    private void UpdateUI(int currentValue)
    {
        healthText.text = currentValue.ToString();
    }

    private void DestroyBase()
    {
        GameManager.Instance.allowSpawning = false;

        GameManager.Instance.baseDestroyed();

        if (CompareTag("MainBase"))
        {
            GameManager.Instance.MainBaseDestroyed();
        }

        Instantiate(GlobalReferences.Instance.explosionEffect, transform.position, Quaternion.identity);

        Destroy(transform.root.gameObject);
    }
}