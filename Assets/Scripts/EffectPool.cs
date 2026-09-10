// EffectPool.cs
using System.Collections.Generic;
using UnityEngine;

public class EffectPool : MonoBehaviour
{
    public static EffectPool Instance;

    [SerializeField] private GameObject collisionEffectPrefab;
    [SerializeField] private int poolSize = 50;
    [SerializeField] private Transform effectParent;

    private Queue<GameObject> effectPool = new Queue<GameObject>();

    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject effect = Instantiate(collisionEffectPrefab,effectParent);

            effect.SetActive(false);
            effectPool.Enqueue(effect);
        }
    }

    public void PlayEffect(Vector3 position)
    {
        if (effectPool.Count == 0)
        {
            return;
        }

        GameObject effect = effectPool.Dequeue();

        effect.transform.position = position;
        effect.SetActive(true);

        ParticleSystem particles = effect.GetComponent<ParticleSystem>();

        if (particles != null)
        {
            particles.Play();

            StartCoroutine(ReturnEffect(effect, particles.main.duration));
        }
    }

    private System.Collections.IEnumerator ReturnEffect(GameObject effect,float duration)
    {
        yield return new WaitForSeconds(duration);

        effect.SetActive(false);
        effectPool.Enqueue(effect);
    }
}