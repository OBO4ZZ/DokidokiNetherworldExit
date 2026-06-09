using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Stage3_Manager : MonoBehaviour
{
    [Header("Scriptable")]
    [SerializeField] private DifficultyManager difficultyManager;

    [Header("MonoBehavior")]
    public Transform[] Floors;
    [SerializeField] private SceneFlowManager sceneFlowManager;
    [SerializeField] private Image timerImage;

    [Header("Prefabs")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Enemy Setting")]
    [SerializeField] private float enemySpawnInterval;
    [SerializeField] private Vector2 defaultEnemyPosition;

    [Header("Difficulty Setting")]
    [SerializeField] private float easyTime;
    [SerializeField] private float normalTime;
    [SerializeField] private float hardTime;

    private float currentLeftTime;
    private float maxLeftTime;

    private bool isEnd = false;

    private void Awake()
    {
        switch (difficultyManager.Stage3)
        {
            case DifficultyManager.Difficulty.Easy:
                currentLeftTime = easyTime;
                break;
            case DifficultyManager.Difficulty.Normal:
                currentLeftTime = normalTime;
                break;
            case DifficultyManager.Difficulty.Hard:
                currentLeftTime = hardTime;
                break;
        }
        maxLeftTime = currentLeftTime;

        timerImage.fillAmount = currentLeftTime / maxLeftTime;

        StartCoroutine(SpawnEnemy());
        StartCoroutine(ReduceTime());
    }

    private IEnumerator ReduceTime()
    {
        yield return new WaitForSeconds(1);

        currentLeftTime--;
        timerImage.fillAmount = currentLeftTime / maxLeftTime;

        if (currentLeftTime <= 0) OnVictory();
        else StartCoroutine(ReduceTime());
    }

    private IEnumerator SpawnEnemy()
    {
        yield return new WaitForSeconds(enemySpawnInterval);
        int randomFloorIndex = Random.Range(0, Floors.Length);

        Transform currentEnemyTransform = Instantiate(enemyPrefab).transform;
        currentEnemyTransform.position = new Vector3(
            Floors[randomFloorIndex].position.x + defaultEnemyPosition.x,
            Floors[randomFloorIndex].position.y + defaultEnemyPosition.y,
            currentEnemyTransform.position.z
        );

        if(!isEnd) StartCoroutine(SpawnEnemy());
    }

    public void OnVictory()
    {
        sceneFlowManager.OnVictory();
    }

    public void OnDefeat()
    {
        sceneFlowManager.OnDefeat();
    }
}
