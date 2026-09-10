using UnityEngine;

public class Enemy_MobController : MonoBehaviour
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

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (avoidingObstacle)
        {
            float distanceMoved = Mathf.Abs(transform.position.x - avoidStartPosition.x);

            // Move sideways while continuing backward
            rb.linearVelocity = new Vector3(sideDirection * sideMoveSpeed,rb.linearVelocity.y,-moveSpeed);

            // Stop sideways movement after required distance
            if (distanceMoved >= sideMoveDistance)
            {
                avoidingObstacle = false;
                sideDirection = 0f;

                rb.linearVelocity = new Vector3(0f,rb.linearVelocity.y,-moveSpeed);
            }

            return;
        }

        // Detect obstacle in front of the enemy mob
        RaycastHit hit;

        Vector3 rayOrigin = transform.position + Vector3.up * 0.5f;

        // Enemy moves backward, so check opposite of transform.forward
        if (Physics.Raycast(rayOrigin,transform.forward,out hit,obstacleDetectDistance,obstacleLayer))
        {
            StartAvoidingObstacle();
        }
        else
        {
            // Normal backward movement
            rb.linearVelocity = new Vector3(0f,rb.linearVelocity.y,-moveSpeed);
        }
    }

    private void StartAvoidingObstacle()
    {
        avoidingObstacle = true;

        // Remember starting X position
        avoidStartPosition = transform.position;

        // Randomly choose left or right
        sideDirection = Random.value > 0.5f ? 1f : -1f;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 rayOrigin = transform.position + Vector3.up * 0.5f;

        // Show detection ray in the enemy's movement direction
        Gizmos.DrawRay(rayOrigin,transform.forward * obstacleDetectDistance);
    }
}