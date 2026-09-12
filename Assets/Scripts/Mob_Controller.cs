using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Mob_Controller : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody rb;
    public HashSet<int> passedGates = new HashSet<int>();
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

    public void ResetMob()
    {
        passedGates.Clear();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EnemyMob"))
        {
            AudioManager.Instance.PlayClashSound();
            // Get the collision position
            Vector3 collisionPosition = collision.contacts[0].point;

            // Create collision effect
            EffectPool.Instance.PlayEffect(collisionPosition);

            MobPool.Instance.ReturnMob(gameObject);

            EnemyMobPool.Instance.ReturnEnemy(collision.gameObject);
        }
    }

}
