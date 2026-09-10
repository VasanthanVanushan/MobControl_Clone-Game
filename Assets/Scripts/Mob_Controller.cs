using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Mob_Controller : MonoBehaviour
{
    public float moveSpeed = 5f;

    [Header("Obstacle Avoidance")]
    public float sideMoveSpeed = 5f;
    public float sideMoveDistance = 2f;
    public float obstacleDetectDistance = 1.5f;
    public LayerMask obstacleLayer;

    private Rigidbody rb;

    private bool avoidingObstacle = false;
    private float sideDirection = 0f;
    private Vector3 avoidStartPosition;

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
        if (avoidingObstacle)
        {
            float distanceMoved = Mathf.Abs(transform.position.x - avoidStartPosition.x);

            // Move sideways
            rb.linearVelocity = new Vector3(sideDirection * sideMoveSpeed,rb.linearVelocity.y,moveSpeed);

            // Stop after reaching the required distance
            if (distanceMoved >= sideMoveDistance)
            {
                avoidingObstacle = false;
                sideDirection = 0f;

                rb.linearVelocity = new Vector3(0f,rb.linearVelocity.y,moveSpeed);
            }

            return;
        }

        // Detect obstacle before hitting it
        RaycastHit hit;

        Vector3 rayOrigin =transform.position + Vector3.up * 0.5f;

        if (Physics.Raycast(rayOrigin,transform.forward,out hit,obstacleDetectDistance,obstacleLayer))
        {
            StartAvoidingObstacle();
        }
        else
        {
            // Normal forward movement
            rb.linearVelocity = new Vector3(0f,rb.linearVelocity.y,moveSpeed
            );
        }
    }

    private void StartAvoidingObstacle()
    {
        avoidingObstacle = true;

        // Remember where the mob started moving sideways
        avoidStartPosition = transform.position;

        // Randomly choose left or right
        sideDirection = Random.value > 0.5f ? 1f : -1f;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EnemyMob"))
        {
            AudioManager.Instance.PlayClashSound();

            Vector3 collisionPosition =collision.contacts[0].point;

            Instantiate(collisionEffect,collisionPosition,Quaternion.identity,collisionEffectParent);

            StartCoroutine(DestroyMobs(collision.gameObject));
        }
    }

    private IEnumerator DestroyMobs(GameObject enemyMob)
    {
        yield return new WaitForSeconds(0.15f);

        Destroy(enemyMob);
        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 rayOrigin =transform.position + Vector3.up * 0.5f;

        Gizmos.DrawRay(rayOrigin,transform.forward * obstacleDetectDistance);
    }
}