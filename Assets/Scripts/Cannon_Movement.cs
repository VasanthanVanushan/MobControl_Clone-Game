using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Cannon_Movement : MonoBehaviour
{
    public float moveSpeed = 7f;

    private bool isDragging = false;
    private float lastMouseX;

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
        if (Input.GetMouseButtonDown(0))
        {
            //Ignore UI clicks
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            isDragging = true;
            lastMouseX = Input.mousePosition.x;

            TrySpawnMob();
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            float currentMouseX = Input.mousePosition.x;
            float mouseDeltaX = currentMouseX - lastMouseX;

            TrySpawnMob();

            transform.position += Vector3.right * mouseDeltaX * moveSpeed * Time.deltaTime;

            lastMouseX = currentMouseX;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        //Clamp cannon position 
        Vector3 position = transform.position; 
        position.x = Mathf.Clamp(position.x, minX, maxX); 
        transform.position = position;

        MoveToNextPosition();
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