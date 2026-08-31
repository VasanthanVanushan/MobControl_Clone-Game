using UnityEngine;
using System.Collections;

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
        //rb.MovePosition(rb.position + Vector3.forward * moveSpeed * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector3(0f,rb.linearVelocity.y,moveSpeed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EnemyMob"))
        {
            StartCoroutine(DestroyMobs(collision.gameObject));
        }
    }

    private IEnumerator DestroyMobs(GameObject enemyMob)
    {
        yield return new WaitForSeconds(0.35f);
        Destroy(enemyMob);
        Destroy(gameObject);
    }
}
