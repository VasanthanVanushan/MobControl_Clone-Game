using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Mob_Controller : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody rb;
    public HashSet<int> passedGates = new HashSet<int>();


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
