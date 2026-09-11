using UnityEngine;
using TMPro;

public class Mob_MultiplierGate : MonoBehaviour
{
    public int multiplier = 2;
    private int gateID;
    public TMP_Text multiplierText;

    private void Awake()
    {
        // Gives this gate a unique ID
        gateID = GetInstanceID();
    }

    private void Start()
    {
        UpdateMultiplierText();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Mob"))
            return;

        Mob_Controller mob = other.GetComponent<Mob_Controller>();

        if (mob == null)
            return;

        // Check if THIS mob already passed THIS gate
        if (mob.passedGates.Contains(gateID))
            return;

        // Mark this specific gate as passed
        mob.passedGates.Add(gateID);

        Vector3 spawnPosition = other.transform.position;
        Quaternion spawnRotation = other.transform.rotation;

        for (int i = 1; i < multiplier; i++)
        {
            Vector3 offset = new Vector3(i * 0.65f, 0f, 0f);

            GameObject newMob = MobPool.Instance.GetMob(spawnPosition + offset,spawnRotation);

            Mob_Controller newMobController = newMob.GetComponent<Mob_Controller>();

            if (newMobController != null)
            {
                // Copy the gates already passed by the original mob
                foreach (int passedGateID in mob.passedGates)
                {
                    newMobController.passedGates.Add(passedGateID);
                }
            }
        }
    }

    public void SetMultiplier(int value)
    {
        multiplier = value;
        UpdateMultiplierText();
    }

    private void UpdateMultiplierText()
    {
        if (multiplierText != null)
        {
            multiplierText.text = "×" + multiplier;
        }
    }
}