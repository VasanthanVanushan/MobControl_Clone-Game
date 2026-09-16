using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;
    private bool isLoading = false;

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
        if (isLoading)
        {
            return;
        }
        isLoading = true;
        
        int currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;

        AudioManager.Instance.RestartGameMusic();

        LoadingScreen.Instance.LoadScene(currentScene);
    }

    public void Home()
    {
        if (isLoading)
        {
            return;
        }
        isLoading = true;
        LoadingScreen.Instance.LoadScene(0);
    }

    public void PlayGame()
    {
        if (isLoading)
        {
            return;
        }
        isLoading = true;
        LoadingScreen.Instance.LoadScene(1);
    }



}
