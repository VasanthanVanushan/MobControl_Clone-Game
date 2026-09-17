using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    public static LoadingScreen Instance;

    [Header("Loading UI")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private TextMeshProUGUI loadingText;

    [Header("Loading Settings")]
    [SerializeField] private float loadingDuration = 2f;

    private Coroutine loadingCoroutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Make sure loading screen starts hidden
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
    }

    public void LoadScene(int sceneIndex)
    {
        // Prevent multiple loading coroutines
        if (loadingCoroutine != null)
        {
            StopCoroutine(loadingCoroutine);
        }

        loadingCoroutine = StartCoroutine(LoadSceneAsync(sceneIndex));
    }

    private IEnumerator LoadSceneAsync(int sceneIndex)
    {
        // Pause the game immediately
        Time.timeScale = 0f;

        // Show loading panel
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(true);
        }

        // Reset loading bar
        if (loadingBarFill != null)
        {
            loadingBarFill.fillAmount = 0f;
        }

        if (loadingText != null)
        {
            loadingText.text = "Loading... 0%";
        }

        // Start loading scene
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);

        // Wait until we manually activate the scene
        operation.allowSceneActivation = false;

        float timer = 0f;

        while (timer < loadingDuration)
        {
            timer += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(timer / loadingDuration);

            if (loadingBarFill != null)
            {
                loadingBarFill.fillAmount = progress;
            }

            if (loadingText != null)
            {
                loadingText.text =
                    "Loading... " + Mathf.RoundToInt(progress * 100) + "%";
            }

            yield return null;
        }

        // Make sure it reaches 100%
        if (loadingBarFill != null)
        {
            loadingBarFill.fillAmount = 1f;
        }

        if (loadingText != null)
        {
            loadingText.text = "Loading... 100%";
        }

        // Small delay at 100%
        yield return new WaitForSecondsRealtime(0.1f);

        // Activate new scene
        operation.allowSceneActivation = true;

        // Wait until scene is actually loaded
        while (!operation.isDone)
        {
            yield return null;
        }

        // Hide loading panel after new scene is ready
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }

        // Resume the game after loading is complete
        Time.timeScale = 1f;

        loadingCoroutine = null;
    }
}