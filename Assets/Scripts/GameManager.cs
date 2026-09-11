using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject gameOverUI;
    public GameObject victoryUI;

    public bool subBaseDestroyed;

    public GameObject mobParent;
    public GameObject enemyMobParent;

    public Transform collisionEffectParent;

    public GameObject newSpawner;
    public GameObject newBaseUI;

    public bool allowSpawning = true;
    

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GameOver()
    {
        Debug.Log("Game Over!");
        ClearMobs();

        //ClearEnemyMobs();

        gameOverUI.gameObject.SetActive(true);

        allowSpawning = false;
    }

    public void baseDestroyed()
    {
        //baseDestroyedUI.gameObject.SetActive(true);
        subBaseDestroyed = true;

        AudioManager.Instance.PlayDemolishSound();

        newSpawner.SetActive(true);
        newBaseUI.SetActive(true);

        ClearMobs();
        ClearEnemyMobs();
    }

    public void ClearMobs()
    {
        StartCoroutine(MobClearing());
    }
    public void ClearEnemyMobs()
    {
        StartCoroutine(EnemyMobClearing());
    }

    private IEnumerator MobClearing()
    {
        yield return new WaitForSeconds(0.25f);

        for (int i = mobParent.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = mobParent.transform.GetChild(i);

            EffectPool.Instance.PlayEffect(child.position);

            MobPool.Instance.ReturnMob(child.gameObject);
        }
    }

    private IEnumerator EnemyMobClearing()
    {
        yield return new WaitForSeconds(0.25f);

        for (int i = enemyMobParent.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = enemyMobParent.transform.GetChild(i);

            EffectPool.Instance.PlayEffect(child.position);

            EnemyMobPool.Instance.ReturnEnemy(child.gameObject);
        }
    }

    public void MainBaseDestroyed()
    {
        AudioManager.Instance.PlayDemolishSound();
        victoryUI.gameObject.SetActive(true);

        allowSpawning = false;
    }

}
