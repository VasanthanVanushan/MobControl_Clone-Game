using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    [Header ("Audio Sources")]
    public AudioSource BGMSource;
    public AudioSource ClashSource;
    public AudioSource DemolishSource;
    public AudioSource CannonSource;
    public AudioSource EndSource;


    [Header ("Audio Clips")]
    public AudioClip gamebgm;
    public AudioClip homeMusic;
    public AudioClip clashSound;
    public AudioClip demolishSound;
    public AudioClip cannonMobSpawnSound;

    public AudioClip gameOverSound;
    public AudioClip victorySound;



    public static AudioManager Instance;

    public void Awake()
    {
         if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.buildIndex);
    }

    private void PlayMusicForScene(int sceneIndex)
    {
        AudioClip musicToPlay;

        if (sceneIndex == 0)
        {
            musicToPlay = homeMusic;
        }
        else
        {
            musicToPlay = gamebgm;
        }

        if (BGMSource.clip != musicToPlay)
        {
            BGMSource.Stop();
            BGMSource.clip = musicToPlay;
            BGMSource.loop = true;
            BGMSource.Play();
        }
    }

    public void RestartGameMusic()
    {
        BGMSource.Stop();
        BGMSource.clip = gamebgm;
        BGMSource.loop = true;
        BGMSource.Play();
    }

    public void PlayClashSound()
    {
        ClashSource.PlayOneShot(clashSound);
    }

    public void PlayDemolishSound()
    {
        DemolishSource.PlayOneShot(demolishSound);
    }

    public void PlayMobSpawnSound()
    {
        CannonSource.PlayOneShot(cannonMobSpawnSound);
    }

    public void PlayGameOverSound()
    {
        BGMSource.Stop();
        EndSource.Stop();
        EndSource.PlayOneShot(gameOverSound);
    }

    public void PlayVictorySound()
    {
        BGMSource.Stop();
        EndSource.Stop();

        StartCoroutine(DelayVictory());
    }

    private IEnumerator DelayVictory()
    {
        yield return new WaitForSeconds(1f);
        DemolishSource.Stop();
        EndSource.PlayOneShot(victorySound);
    }

}
