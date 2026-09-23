using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;
    private bool isLoading = false;
    public int streakCount;

    public GameObject aboutPanel;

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

    public void Start()
    {
        streakCount = PlayerPrefs.GetInt("StreakCount", 0);
    }

    
    //Button for restart
    public void RestartGame()
    {
        if (isLoading)
        {
            return;
        }
        isLoading = true;


        streakCount = 0;
        PlayerPrefs.SetInt("StreakCount", streakCount);
        PlayerPrefs.Save();
        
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

    public void PauseHome()
    {
        if (isLoading)
        {
            return;
        }
        isLoading = true;

        streakCount = 0;
        PlayerPrefs.SetInt("StreakCount", streakCount);
        PlayerPrefs.Save();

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

    public void NextGame()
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

    public void ShowAbout()
    {
        aboutPanel.SetActive(true);
    }

    public void HideAbout()
    {
        aboutPanel.SetActive(false);
    }

    private void OnApplicationQuit()
    {
        if ((SceneManager.GetActiveScene().buildIndex == 1) && !GameManager.Instance.gameVictoryTriggered)
        {
            streakCount = 0;
            PlayerPrefs.SetInt("StreakCount", 0);
            PlayerPrefs.Save();
        }
    }


}
