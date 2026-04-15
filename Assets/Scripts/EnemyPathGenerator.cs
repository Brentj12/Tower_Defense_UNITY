using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPathGenerator : MonoBehaviour
{
    public List<EnemyClass> debugEnemiesData;
    public GameObject debugEnemy;
    public float spawnInterval = 2f;
    public float initialDelay = 3f;

    public GridGenerator gridGeneratorScript;
    private List<Vector3> enemyPath;

    public void StartSpawningEnemies()
    {
        enemyPath = gridGeneratorScript.GetImportantPoints();

        // Comment when done debugging pleas
        // DebugPath(); 
        StartCoroutine(SpawnEnemiesCoroutine());

        // Uncomment line below for development
        // SpawnEnemy();

    }

    private IEnumerator SpawnEnemiesCoroutine()
    {
        yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            SpawnEnemyRandom();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void DebugPath()
    {
        if (enemyPath == null || enemyPath.Count == 0)
        {
            Debug.LogWarning("Enemy path is empty! Make sure GetEnemyPath() was called first.");
            return;
        }

        foreach (Vector3 pathPoint in enemyPath)
        {
            GameObject enemy = Instantiate(debugEnemy, pathPoint, Quaternion.identity);
        }
    }

    public void SpawnEnemy(EnemyClass enemyClass)
    {
        enemyPath = gridGeneratorScript.GetImportantPoints();

        if (enemyClass == null)
        {
            Debug.LogError("Enemy prefab not set in EnemyClass!");
            return;
        }

        GameObject newEnemy = Instantiate(enemyClass.enemy, enemyPath[0], Quaternion.identity);
        EnemyMovement movement = newEnemy.AddComponent<EnemyMovement>();
        movement.Initialize(enemyPath, enemyClass.speed, enemyClass);
    }

    private void SpawnEnemyRandom()
    {
        if (debugEnemiesData == null || debugEnemiesData.Count == 0)
        {
            Debug.LogError("Enemy prefab not set in EnemyClass!");
            return;
        }

        int randomIndex = Random.Range(0, debugEnemiesData.Count);
        EnemyClass debugEnemyData = debugEnemiesData[randomIndex];

        GameObject newEnemy = Instantiate(debugEnemyData.enemy, enemyPath[0], Quaternion.identity);
        EnemyMovement movement = newEnemy.AddComponent<EnemyMovement>();
        movement.Initialize(enemyPath, debugEnemyData.speed, debugEnemyData);
    }
}
