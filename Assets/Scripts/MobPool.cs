using System.Collections.Generic;
using UnityEngine;

public class MobPool : MonoBehaviour
{
    public static MobPool Instance;

    [SerializeField] private GameObject mobPrefab;
    [SerializeField] private int poolSize = 200;
    [SerializeField] private Transform mobParent;

    private Queue<GameObject> mobPool = new Queue<GameObject>();
    private HashSet<GameObject> pooledMobs = new HashSet<GameObject>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        for (int i = 0; i < poolSize; i++)
        {
            CreateMob();
        }
    }

    private GameObject CreateMob()
    {
        GameObject mob = Instantiate(mobPrefab, mobParent);

        mob.SetActive(false);

        mobPool.Enqueue(mob);
        pooledMobs.Add(mob);

        return mob;
    }

    public GameObject GetMob(Vector3 position, Quaternion rotation, bool activate = true)
    {
        if (mobPool.Count == 0)
        {
            CreateMob();
        }

        GameObject selectedMob = mobPool.Dequeue();

        pooledMobs.Remove(selectedMob);

        Mob_Controller mobController = selectedMob.GetComponent<Mob_Controller>();

        if (mobController != null)
        {
            mobController.ResetMob();
        }

        selectedMob.transform.SetPositionAndRotation(position, rotation);

        if (activate)
        {
            selectedMob.SetActive(true);
        }

        return selectedMob;
    }

    public void ReturnMob(GameObject mob)
    {
        if (mob == null)
            return;

        // Prevent duplicate returns
        if (pooledMobs.Contains(mob))
            return;

        mob.SetActive(false);

        pooledMobs.Add(mob);
        mobPool.Enqueue(mob);
    }

    public int GetAvailableMobCount()
    {
        return mobPool.Count;
    }
}