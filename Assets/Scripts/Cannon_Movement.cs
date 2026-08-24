using UnityEngine;

public class Cannon_Movement : MonoBehaviour
{
    public float moveSpeed = 7f;

    private bool isDragging = false;
    private float lastMouseX;

    public Mob_Spawner mobSpawner;
    
    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            transform.position += Vector3.left * moveSpeed * Time.deltaTime;;
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.position += Vector3.right * moveSpeed * Time.deltaTime;;
        }

        // Mouse button pressed
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            lastMouseX = Input.mousePosition.x;

            mobSpawner.SpawnMob();
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            float currentMouseX = Input.mousePosition.x;
            float mouseDeltaX = currentMouseX - lastMouseX;

            mobSpawner.SpawnMob();

            transform.position += Vector3.right * mouseDeltaX * moveSpeed * Time.deltaTime;

            lastMouseX = currentMouseX;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
    }
}