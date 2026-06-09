using System.Collections;
using UnityEngine;

public class Stage3_Tanker : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject healthBarPrefab;

    [Header("MonoBehavior")]
    [SerializeField] private Stage3_Manager manager;
    [SerializeField] private DifficultyManager difficultyManager;
    [SerializeField] private Canvas canvas;

    [Header("Position")]
    [SerializeField] private Vector2 defaultPosition;

    [Header("Interval")]
    [SerializeField] private float moveInterval;

    [Header("Difficulty Setting")]
    [SerializeField] private int easyHealth;
    [SerializeField] private int normalHealth;
    [SerializeField] private int hardHealth;

    private int currentHealth;
    private int healthCapacity;

    private Stage3_HealthBar healthBar;

    private void Awake()
    {
        StartCoroutine(MoveFloor());

        switch (difficultyManager.Stage3)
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
    }

    public void ReduceHealth()
    {
        currentHealth--;
        if(currentHealth <= 0)
        {
            manager.OnDefeat();
        }
        healthBar.SetHealth(healthCapacity, currentHealth);
    }

    public void IncreaseHealth()
    {
        currentHealth++;
        if(currentHealth > healthCapacity) currentHealth = healthCapacity;
        healthBar.SetHealth(healthCapacity, currentHealth);
    }

    private IEnumerator MoveFloor()
    {
        int randomFloor = Random.Range(0, manager.Floors.Length);

        transform.position = new Vector3(
            defaultPosition.x,
            defaultPosition.y + manager.Floors[randomFloor].transform.position.y,
            transform.position.z
        );

        yield return new WaitForSeconds(moveInterval);

        StartCoroutine(MoveFloor());
    }
}
