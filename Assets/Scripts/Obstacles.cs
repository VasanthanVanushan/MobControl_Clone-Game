using System.Collections;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Obstacle Settings")]
    public int requiredMobs = 30;

    private int mobCount = 0;

    public GameObject brokenEffect;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mob"))
        {
            mobCount++;

            //Debug.Log("Mobs hit obstacle: " + mobCount);

            if (mobCount >= requiredMobs)
            {
                Instantiate(brokenEffect,transform.position,Quaternion.identity);
                StartCoroutine(BreakObstacles());
            }
        }
    }

    private IEnumerator BreakObstacles()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}