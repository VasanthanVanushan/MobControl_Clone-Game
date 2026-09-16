using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Cannon_Movement : MonoBehaviour
{
    public float moveSpeed = 0.02f;

    private bool isDragging = false;
    private float lastFingerX;

    public Mob_Spawner mobSpawner;

    public float minX = -8f; 
    public float maxX = 8f;

    public Transform endPoint1;
    private Vector3 nextCannonPosition;
    private bool hasMovedToNextPosition = false;

    public Animator playerAnimator;
    public GameObject speedEffect;
    
    void Start()
    {
        nextCannonPosition = endPoint1.position;
    }

    void Update()
    {
        // Completely ignore cannon input while paused
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused())
        {
            isDragging = false;
            return;
        }

        // Mouse button pressed
        HandleTouchInput();

        MoveToNextPosition();
    }

    private void HandleTouchInput()
    {
        // No touch = no spawning
        if (Input.touchCount == 0)
        {
            isDragging = false;
            return;
        }

        Touch touch = Input.GetTouch(0);

        // Finger touched the screen
        if (touch.phase == TouchPhase.Began)
        {
            // Ignore UI touches
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            {
                isDragging = false;
                return;
            }

            isDragging = true;
            lastFingerX = touch.position.x;
        }

        // If finger is currently touching the screen
        if (isDragging)
        {
            // Spawn mob continuously while finger is touching
            TrySpawnMob();

            // Move cannon only when the finger moves
            if (touch.phase == TouchPhase.Moved)
            {
                float currentFingerX = touch.position.x;

                // Calculate horizontal finger movement
                float deltaX = currentFingerX - lastFingerX;

                // Move cannon based on finger movement
                transform.position += Vector3.right * deltaX * moveSpeed;

                // Update previous finger position
                lastFingerX = currentFingerX;
            }
        }

        // Finger released
        if (touch.phase == TouchPhase.Ended ||
            touch.phase == TouchPhase.Canceled)
        {
            isDragging = false;
        }

        // Clamp cannon position
        Vector3 position = transform.position;

        position.x = Mathf.Clamp(position.x, minX, maxX);

        transform.position = position;
    }



    private void TrySpawnMob()
    {
        if (GameManager.Instance == null)
            return;

        if (!GameManager.Instance.allowSpawning)
            return;

        if (mobSpawner == null)
            return;

        mobSpawner.SpawnMob();
    }

    private void MoveToNextPosition()
    {
        if (GameManager.Instance == null)
            return;

        if (!GameManager.Instance.subBaseDestroyed)
            return;

        if (hasMovedToNextPosition)
            return;


        hasMovedToNextPosition = true;

        speedEffect.gameObject.SetActive(true);       

        StartCoroutine(Delay());
        
    }

    private IEnumerator Delay()
    {
        yield return new WaitForSeconds(1f);
        playerAnimator.SetTrigger("NewPosition");


        GameManager.Instance.ClearMobs();
        GameManager.Instance.ClearEnemyMobs();

        yield return new WaitForSeconds(2f);
        GameManager.Instance.allowSpawning = true;
    }

    
}