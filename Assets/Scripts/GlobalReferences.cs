using UnityEngine;

public class GlobalReferences : MonoBehaviour
{
    public GameObject brokenEffect;
    public GameObject collisionEffect;
    public GameObject explosionEffect;
    

    public static GlobalReferences Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}