using UnityEngine;

public class Mob_Spawner : MonoBehaviour
{
    public GameObject mobPrefab;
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

                Instantiate(mobPrefab, spawnPoint.position, Quaternion.identity, mobParent);

                spawnTimer = 0f;
            }
        }
    }

}