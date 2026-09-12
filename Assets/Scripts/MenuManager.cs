using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;

    public void Awake()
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

    
    //Button for restart
    public void RestartGame()
    {
        int currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;

        AudioManager.Instance.RestartGameMusic();

        LoadingScreen.Instance.LoadScene(currentScene);
    }

    public void Home()
    {
        LoadingScreen.Instance.LoadScene(0);
    }

    public void PlayGame()
    {
        LoadingScreen.Instance.LoadScene(1);
    }



}
