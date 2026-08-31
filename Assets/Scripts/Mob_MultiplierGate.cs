using UnityEngine;

public class Mob_MultiplierGate : MonoBehaviour
{
    public int multiplier = 2;
    public GameObject mobPrefab;
    public Transform mobParent;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Mob"))
            return;

        Mob_Controller mob = other.GetComponent<Mob_Controller>();

        if (mob == null || mob.hasPassedMultiplier)
            return;

        mob.hasPassedMultiplier = true;

        Vector3 spawnPosition = other.transform.position;

        for (int i = 1; i < multiplier; i++)
        {
            Vector3 offset = new Vector3(i * 0.65f, 0f, 0f);

            GameObject newMob = Instantiate(mobPrefab, spawnPosition + offset,other.transform.rotation,mobParent);

            Mob_Controller newMobController = newMob.GetComponent<Mob_Controller>();

            if (newMobController != null)
            {
                newMobController.hasPassedMultiplier = true;
            }
        }

    }
}