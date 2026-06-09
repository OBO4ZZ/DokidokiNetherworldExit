using System.Collections;
using UnityEngine;

using Random = UnityEngine.Random;

public class Stage6_SpawnManager : MonoBehaviour
{
    [Header("Scriptable")]
    [SerializeField] private DifficultyManager difficultyManager;

    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Enemy")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn")]
    [SerializeField] private float spawnRadius;

    [Header("Difficulty")]
    [SerializeField] private float easySpawnDelay;
    [SerializeField] private float normalSpawnDelay;
    [SerializeField] private float hardSpawnDelay;

    [Header("Pattern Setting")]
    [SerializeField] private float pattern1SpawnDelay;
    [SerializeField] private float pattern2SpawnDelay;
    
    private float currentSpawnDelay;

    /// <summary>
    /// 1 / spawnDelay is actual spawn delay not just 'spawnDelay'
    /// </summary>
    private float spawnDelay;

    private void Awake()
    {
        spawnDelay = 1;

        switch (difficultyManager.Stage6)
        {
            case DifficultyManager.Difficulty.Easy:
                currentSpawnDelay = easySpawnDelay;
                break;
            case DifficultyManager.Difficulty.Normal:
                currentSpawnDelay = normalSpawnDelay;
                break;
            case DifficultyManager.Difficulty.Hard:
                currentSpawnDelay = hardSpawnDelay;
                break;
        }

        StartGame();
    }
    private void StartGame()
    {
        StartCoroutine(SpawnEnemyByCoroutine());

        switch(difficultyManager.Stage6)
        {
            case DifficultyManager.Difficulty.Easy:
                break;
            case DifficultyManager.Difficulty.Normal:
                StartCoroutine(SpawnPattern2());
                break;
            case DifficultyManager.Difficulty.Hard:
                StartCoroutine(SpawnPattern1());
                StartCoroutine(SpawnPattern2());
                break;
        }
    }

    private IEnumerator SpawnPattern1()
    {
        yield return new WaitForSeconds(pattern1SpawnDelay);

        for (float index = 0; index < Mathf.PI * 2; index += (Mathf.PI * 2) / 8) SpawnEnemy(index);
    }

    private IEnumerator SpawnPattern2()
    {
        yield return new WaitForSeconds(pattern2SpawnDelay);

        for (float index = 0; index < Mathf.PI * 2; index += (Mathf.PI * 2) / 15) StartCoroutine(SpawnEnemyWithDelay(index, index * 0.3f));
    }

    private IEnumerator SpawnEnemyWithDelay(float angle, float delay)
    {
        yield return new WaitForSeconds(delay);
        SpawnEnemy(angle);
    }

    private IEnumerator SpawnEnemyByCoroutine()
    {
        yield return new WaitForSeconds(1/spawnDelay);
        spawnDelay += currentSpawnDelay;

        float angle = Random.Range(0, Mathf.PI * 2);

        SpawnEnemy(angle);

        StartCoroutine(SpawnEnemyByCoroutine());
    }

    private void SpawnEnemy(float angle)
    {
        GameObject enemyTransform = Instantiate(enemyPrefab);
        enemyTransform.transform.position = new Vector3(
            Mathf.Cos(angle) * spawnRadius,
            Mathf.Sin(angle) * spawnRadius,
            enemyTransform.transform.position.z
        );

        enemyTransform.GetComponent<Stage6_Enemy>().Initialize(player);
    }
}
