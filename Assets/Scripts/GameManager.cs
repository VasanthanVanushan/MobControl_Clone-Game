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

    public GameObject newSpawner;
    public GameObject newBaseUI;

    public bool allowSpawning = true;
    private bool gameOverTriggered = false;
    private bool gameVictoryTriggered = false;


    public int streakCount;
    public int topScoreStreak;

    public TextMeshProUGUI currentStreak;
    public TextMeshProUGUI streakRecord;

    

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

    private void Start()
    {
        streakCount = PlayerPrefs.GetInt("StreakCount", 0);
        topScoreStreak = PlayerPrefs.GetInt("TopScoreStreak", 0);

        currentStreak.text = "Current Streak : " + streakCount;
        streakRecord.text = "Streak Record : " + topScoreStreak;
    }


    public void GameOver()
    {
        if (gameOverTriggered)
            return;
        //Debug.Log("Game Over!");

        allowSpawning = false;

        ClearMobs();
        //ClearEnemyMobs();

        AudioManager.Instance.PlayGameOverSound();

        StartCoroutine(DelayGameOver());
        //gameOverUI.gameObject.SetActive(true);

        gameOverTriggered = true;
    }

    public void baseDestroyed()
    {
        subBaseDestroyed = true;

        allowSpawning = false;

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

            //EffectPool.Instance.PlayEffect(child.position);

            MobPool.Instance.ReturnMob(child.gameObject);
        }
    }

    private IEnumerator EnemyMobClearing()
    {
        yield return new WaitForSeconds(0.25f);

        for (int i = enemyMobParent.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = enemyMobParent.transform.GetChild(i);

            //EffectPool.Instance.PlayEffect(child.position);

            EnemyMobPool.Instance.ReturnEnemy(child.gameObject);
        }
    }

    public void MainBaseDestroyed()
    {
        if (gameVictoryTriggered)
            return;

        AudioManager.Instance.PlayVictorySound();
        StartCoroutine(DelayVictory());
        //victoryUI.gameObject.SetActive(true);

        allowSpawning = false;

        gameVictoryTriggered = true;
    }


    private IEnumerator DelayGameOver()
    {
        yield return new WaitForSeconds(0.5f);
        gameOverUI.gameObject.SetActive(true);

        
        streakCount = 0;
        PlayerPrefs.SetInt("StreakCount", streakCount);
        PlayerPrefs.Save();

        Debug.Log("Streak" + streakCount);
        Debug.Log("Top : "+ topScoreStreak);
    }

    private IEnumerator DelayVictory()
    {
        yield return new WaitForSeconds(1f);
        
        streakCount++;

        if(topScoreStreak < streakCount)
        {
            topScoreStreak = streakCount;
            PlayerPrefs.SetInt("TopScoreStreak", topScoreStreak);
        }

        PlayerPrefs.SetInt("StreakCount", streakCount);
        PlayerPrefs.Save();

        currentStreak.text = "Current Streak : " + streakCount;
        streakRecord.text = "Streak Record : " + topScoreStreak;

        victoryUI.gameObject.SetActive(true);

        Debug.Log("Streak" + streakCount);
        Debug.Log("Top : "+ topScoreStreak);
    }

}
