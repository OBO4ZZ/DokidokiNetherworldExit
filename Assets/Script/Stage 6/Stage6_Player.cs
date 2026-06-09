using TMPro;
using UnityEngine;

public class Stage6_Player : MonoBehaviour
{
    [Header("Scriptable")]
    [SerializeField] private DifficultyManager difficultyManager;
    [SerializeField] private Stage6_KeyManager stage6_KeyManager;

    [Header("MonoBehavior")]
    [SerializeField] private Stage6_Manager stage6_Manager;
    [SerializeField] private Stage6_HealthManager healthManager;

    [Header("Player Stat")]
    [SerializeField] private float speed;

    [Header("Damage Difficulty")]
    [SerializeField] private int level1Damage;
    [SerializeField] private int level2Damage;
    [SerializeField] private int level3Damage;
    [SerializeField] private int level4Damage;

    [Header("Health Difficulty")]
    [SerializeField] private int easyHealth;
    [SerializeField] private int normalHealth;
    [SerializeField] private int hardHealth;

    private int health;

    private Rigidbody2D rigidBody;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();

        switch(difficultyManager.Stage6)
        {
            case DifficultyManager.Difficulty.Easy:
                health = easyHealth;
                break;
            case DifficultyManager.Difficulty.Normal:
                health = normalHealth;
                break;
            case DifficultyManager.Difficulty.Hard:
                health = hardHealth;
                break;
        }

        healthManager.SetHealth(health);
    }

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        Vector3 moveRate = Vector3.zero;

        bool isLeft = Input.GetKey(stage6_KeyManager.LeftKey) || Input.GetKey(KeyCode.A);
        bool isRight = Input.GetKey(stage6_KeyManager.RightKey) || Input.GetKey(KeyCode.D);
        bool isDown = Input.GetKey(stage6_KeyManager.DownKey) || Input.GetKey(KeyCode.S);
        bool isUp = Input.GetKey(stage6_KeyManager.UpKey) || Input.GetKey(KeyCode.W);

        if(isLeft) moveRate.x -= 1;
        if(isRight) moveRate.x += 1;
        if(isDown) moveRate.y -= 1;
        if(isUp) moveRate.y += 1;
        
        moveRate.Normalize();
        moveRate *= speed;

        rigidBody.linearVelocity = moveRate;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        HandleHit(collision);
    }

    private void HandleHit(Collider2D collusion)
    {
        Stage6_Enemy enemy;

        if(collusion.TryGetComponent(out enemy))
        {
            switch(enemy.Level)
            {
                case Stage6_Enemy.LevelType.One:
                    health -= level1Damage;
                    break;
                case Stage6_Enemy.LevelType.Two:
                    health -= level2Damage;
                    break;
                case Stage6_Enemy.LevelType.Three:
                    health -= level3Damage;
                    break;
                case Stage6_Enemy.LevelType.Four:
                    health -= level4Damage;
                    break;
            }

            if (health <= 0)
            {
                stage6_Manager.DefeatGame();

                healthManager.SetHealth(0);
            }
            else healthManager.SetHealth(health);
        }
    }
}
