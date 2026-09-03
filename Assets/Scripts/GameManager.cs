using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextMeshProUGUI gameOverUI;
    public TextMeshProUGUI baseDestroyedUI;

    public bool subBaseDestroyed;

    public GameObject mobParent;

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
    }

    public void baseDestroyed()
    {
        baseDestroyedUI.gameObject.SetActive(true);
        subBaseDestroyed = true;


        ClearMobs();
    }

    public void ClearMobs()
    {
        for (int i = mobParent.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(mobParent.transform.GetChild(i).gameObject);
        }
    }

}
