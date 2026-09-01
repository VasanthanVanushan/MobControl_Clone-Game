using UnityEngine;

public class GateMovement : MonoBehaviour
{
    [Header("Movement")]
    public float movementRange = 5f;
    public float moveSpeed = 3f;

    [Range(0f, 1f)]
    public float movementChance = 0.5f;

    private float startingX;
    private int direction;
    private bool canMove;

    private void Start()
    {
        startingX = transform.position.x;

        // Randomly decide whether this gate moves
        canMove = Random.value < movementChance;

        // Random starting direction
        direction = Random.value > 0.5f ? 1 : -1;
    }

    private void Update()
    {
        // If this gate was selected to stay still
        if (!canMove)
            return;

        transform.Translate(
            Vector3.right * direction * moveSpeed * Time.deltaTime
        );

        float minX = startingX - movementRange;
        float maxX = startingX + movementRange;

        if (transform.position.x >= maxX)
        {
            direction = -1;
        }
        else if (transform.position.x <= minX)
        {
            direction = 1;
        }
    }
}