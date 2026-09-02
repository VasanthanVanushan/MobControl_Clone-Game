using UnityEngine;

public class PlayerAreaTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EnemyMob"))
        {
            GameManager.Instance.GameOver();
        }
    }
}
