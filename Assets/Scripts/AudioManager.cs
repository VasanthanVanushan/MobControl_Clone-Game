using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header ("Audio Sources")]
    public AudioSource BGMSource;
    public AudioSource ClashSource;
    public AudioSource DemolishSource;


    [Header ("Audio Clips")]
    public AudioClip bgm;
    public AudioClip clashSound;
    public AudioClip demolishSound;


    public static AudioManager Instance;

    public void Awake()
    {
         if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        BGMSource.clip = bgm;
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

}
