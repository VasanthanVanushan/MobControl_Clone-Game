using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Mob_Controller : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody rb;
    public HashSet<int> passedGates = new HashSet<int>();

    public GameObject collisionEffect;
    public Transform collisionEffectParent;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        collisionEffectParent = GameObject.FindGameObjectWithTag("CollisionEffect").transform;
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
            AudioManager.Instance.PlayClashSound();
            // Get the collision position
            Vector3 collisionPosition = collision.contacts[0].point;

            // Create collision effect
            Instantiate(collisionEffect, collisionPosition, Quaternion.identity,collisionEffectParent);
            StartCoroutine(DestroyMobs(collision.gameObject));
        }
    }

    private IEnumerator DestroyMobs(GameObject enemyMob)
    {
        yield return new WaitForSeconds(0.15f);
        Destroy(enemyMob);
        Destroy(gameObject);
    }
}
