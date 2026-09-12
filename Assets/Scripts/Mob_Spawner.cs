using UnityEngine;

public class Mob_Spawner : MonoBehaviour
{
    public Transform spawnPoint;
    public float spawnInterval = 1f;
    private float spawnTimer = 0f;
    public Transform mobParent;

    public Animator cannonAnimator;

    void Update()
    {
        spawnTimer += Time.deltaTime;
    }


    public void SpawnMob()
    {
        if (GameManager.Instance.allowSpawning)
        {
            if (spawnTimer >= spawnInterval)
            {
                if (cannonAnimator != null)
                {
                    cannonAnimator.SetTrigger("MobSpawn");
                }

                ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();

                foreach (ParticleSystem particle in particles)
                {
                    particle.Play();
                }

                AudioManager.Instance.PlayMobSpawnSound();
                MobPool.Instance.GetMob(spawnPoint.position,Quaternion.identity);

                spawnTimer = 0f;
            }
        }
    }

}