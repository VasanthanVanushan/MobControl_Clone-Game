using System.Collections;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Obstacle Settings")]
    public int requiredMobs = 30;

    private int mobCount = 0;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mob") || collision.gameObject.CompareTag("EnemyMob"))
        {
            mobCount++;

            //Debug.Log("Mobs hit obstacle: " + mobCount);

            if (mobCount >= requiredMobs)
            {
                Instantiate(GlobalReferences.Instance.brokenEffect,transform.position,Quaternion.identity);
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