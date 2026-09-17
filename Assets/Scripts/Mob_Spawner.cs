using UnityEngine;
using UnityEngine.EventSystems;

public class Mob_Spawner : MonoBehaviour
{
    public Transform spawnPoint;
    public float spawnInterval = 1f;
    private float spawnTimer = 0f;

    public Animator cannonAnimator;
    public GameObject spawnEffect;

    void Update()
    {
        spawnTimer += Time.deltaTime;
    }


    public void SpawnMob()
    {
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused())
            return;
        
         if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
            
        if (GameManager.Instance.allowSpawning)
        {
            if (spawnTimer >= spawnInterval)
            {
                if (cannonAnimator != null)
                {
                    cannonAnimator.SetTrigger("MobSpawn");
                }

                AudioManager.Instance.PlayMobSpawnSound();

                MobPool.Instance.GetMob(spawnPoint.position,Quaternion.identity);
                
                if (spawnEffect != null)
                {
                    Instantiate(spawnEffect,spawnPoint.position,Quaternion.identity);
                }

                spawnTimer = 0f;
            }
        }
    }

}