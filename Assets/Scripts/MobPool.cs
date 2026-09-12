using System.Collections.Generic;
using UnityEngine;

public class MobPool : MonoBehaviour
{
    public static MobPool Instance;

    [SerializeField] private GameObject mobPrefab;
    [SerializeField] private int poolSize = 200;
    [SerializeField] private Transform mobParent;

    private Queue<GameObject> mobPool = new Queue<GameObject>();

    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject mob = Instantiate(mobPrefab, mobParent);
            mob.SetActive(false);
            mobPool.Enqueue(mob);
        }
    }

    public GameObject GetMob(Vector3 position, Quaternion rotation, bool activate = true)
    {
        if (mobPool.Count == 0)
        {
            GameObject mob = Instantiate(mobPrefab, mobParent);
            mob.SetActive(false);
            mobPool.Enqueue(mob);
        }

        GameObject selectedMob = mobPool.Dequeue();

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
        mob.SetActive(false);
        mobPool.Enqueue(mob);
    }
}