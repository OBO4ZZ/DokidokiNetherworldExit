using System.Collections;
using UnityEngine;

public class Stage3_Player : MonoBehaviour
{
    [Header("Scriptable")]
    [SerializeField] private Stage3_KeyManager keyManager;
    [SerializeField] private DifficultyManager difficultyManager;

    [Header("MonoBehavior")]
    [SerializeField] private Stage3_Manager manager;
    [SerializeField] private Canvas canvas;

    [Header("Prefabs")]
    [SerializeField] private GameObject healthBarPrefab;
    [SerializeField] private GameObject healPrefab;

    [Header("Position")]
    [SerializeField] private int startFloor;
    [SerializeField] private Vector2 defaultPosition;

    [Header("Difficulty Setting")]
    [SerializeField] private int easyHealth;
    [SerializeField] private int normalHealth;
    [SerializeField] private int hardHealth;

    [Header("Heal Interval")]
    [SerializeField] private float healInterval;

    private int currentFloor;

    private int healthCapacity;
    private int currentHealth;

    private Stage3_HealthBar healthBar;

    private void Awake()
    {
        currentFloor = startFloor;
        SyncFloor();

        switch(difficultyManager.Stage3)
        {
            case DifficultyManager.Difficulty.Easy:
                currentHealth = easyHealth;
                break;
            case DifficultyManager.Difficulty.Normal:
                currentHealth = normalHealth;
                break;
            case DifficultyManager.Difficulty.Hard:
                currentHealth = hardHealth;
                break;
        }

        healthCapacity = currentHealth;

        healthBar = Instantiate(healthBarPrefab, canvas.transform).GetComponent<Stage3_HealthBar>();

        healthBar.target = transform;
        healthBar.SetHealth(healthCapacity, currentHealth);

        StartCoroutine(GenerateHeal());
    }

    private IEnumerator GenerateHeal()
    {
        yield return new WaitForSeconds(healInterval);

        Instantiate(healPrefab).transform.position = transform.position;

        StartCoroutine(GenerateHeal());
    }

    private void Update()
    {
        HandleInput();
        SyncFloor();
    }

    public void ReduceHealth()
    {
        currentHealth--;
        if (currentHealth <= 0) manager.OnDefeat();
        healthBar.SetHealth(healthCapacity, currentHealth);
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(keyManager.UpKey)) currentFloor++;
        if (Input.GetKeyDown(keyManager.DownKey)) currentFloor--;
    }

    private void SyncFloor()
    {
        if(currentFloor < 0) currentFloor = 0;
        if(currentFloor >= manager.Floors.Length) currentFloor = manager.Floors.Length - 1;
        
        transform.position = new Vector3(
            defaultPosition.x, 
            defaultPosition.y + manager.Floors[currentFloor].position.y, 
            transform.position.z
        );
    }
}
