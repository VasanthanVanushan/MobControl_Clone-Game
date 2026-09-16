using UnityEngine;
using TMPro;

public class Mob_MultiplierGate : MonoBehaviour
{
    public int multiplier = 2;
    private int gateID;

    public TMP_Text multiplierText;
    public float spacing = 1f;

    private void Awake()
    {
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

        // Check if this mob already passed this gate
        if (mob.passedGates.Contains(gateID))
            return;

        // Mark this gate as passed
        mob.passedGates.Add(gateID);

        Vector3 spawnPosition = other.transform.position;
        Quaternion spawnRotation = other.transform.rotation;

        float direction;

        if (transform.position.x < 0f)
        {
            direction = 1f;
        }
        else
        {
            direction = -1f;
        }

        for (int i = 1; i < multiplier; i++)
        {
            float xOffset = i * spacing * direction;
            Vector3 newSpawnPosition = spawnPosition + new Vector3(xOffset,0f,0f);
            

            // Get mob WITHOUT activating it
            GameObject newMob = MobPool.Instance.GetMob(newSpawnPosition,spawnRotation,false);

            Mob_Controller newMobController = newMob.GetComponent<Mob_Controller>();

            if (newMobController != null)
            {
                // Make sure this is a fresh mob
                newMobController.passedGates.Clear();

                // Copy the gates already passed by the original mob
                foreach (int passedGateID in mob.passedGates)
                {
                    newMobController.passedGates.Add(passedGateID);
                }
            }

            // Activate only AFTER passedGates has been copied
            newMob.SetActive(true);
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