using UnityEngine;

public class Enemy_MobController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        //rb.MovePosition(rb.position + Vector3.back * moveSpeed * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector3(0f,rb.linearVelocity.y,-moveSpeed);
    }
}