using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextMeshProUGUI gameOverUI;
    public TextMeshProUGUI baseDestroyedUI;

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
        gameOverUI.gameObject.SetActive(true);

        allowSpawning = false;
    }

    public void baseDestroyed()
    {
        //baseDestroyedUI.gameObject.SetActive(true);
        subBaseDestroyed = true;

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
        baseDestroyedUI.gameObject.SetActive(true);

        allowSpawning = false;
    }

}
