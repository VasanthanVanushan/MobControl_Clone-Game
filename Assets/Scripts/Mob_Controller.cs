using UnityEngine;

public class Mob_Controller : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody rb;
    public bool hasPassedMultiplier = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + Vector3.forward * moveSpeed * Time.fixedDeltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EnemyMob"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
