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
    public GameObject collisionEffect;
    public Transform collisionEffectParent;

    public GameObject newSpawner;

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
        
        gameOverUI.gameObject.SetActive(true);

        allowSpawning = false;
    }

    public void baseDestroyed()
    {
        //baseDestroyedUI.gameObject.SetActive(true);
        subBaseDestroyed = true;

        AudioManager.Instance.PlayDemolishSound();

        newSpawner.SetActive(true);
    }

    public void ClearMobs()
    {
        StartCoroutine(MobClearing());
        
    }

    private IEnumerator MobClearing()
    {
        yield return new WaitForSeconds(0.25f);

        for (int i = mobParent.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = mobParent.transform.GetChild(i);
            Instantiate(collisionEffect,child.position, Quaternion.identity,collisionEffectParent);
            
            Destroy(child.gameObject);
        }
    }

    public void MainBaseDestroyed()
    {
        ClearMobs();

        AudioManager.Instance.PlayDemolishSound();
        victoryUI.gameObject.SetActive(true);

        allowSpawning = false;
    }

}
