using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextMeshProUGUI gameOverUI;
    public TextMeshProUGUI baseDestroyedUI;

    public bool subBaseDestroyed;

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
    }
}
