using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class WaveManager : MonoBehaviour
{
    [Header("Spawner")]
    public EnemyPathGenerator enemyGenerator;
    [Header("UI")]
    public Button nextWaveButton;
    [Header("Wave Data")]
    public WavesTemplate waveAsset;
    public int CurrentWave => currentWaveIndex + 1;
    public int TotalWaves => waveAsset != null ? waveAsset.enemyWaveSpawnTimers.Length : 0;
    private int currentWaveIndex;
    private bool isSpawning;
    private Coroutine spawnCoroutine;

    void Start()
    {
        GameManager.StartGame();
        nextWaveButton.onClick.AddListener(StartWave);
        nextWaveButton.gameObject.SetActive(true);
        currentWaveIndex = 0;
    }

    public void ResetWaves()
    {
        // Stop any active wave spawning
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }

        // Reset wave counter
        currentWaveIndex = 0;
        isSpawning = false;

        // Show the next wave button
        if (nextWaveButton != null)
        {
            nextWaveButton.gameObject.SetActive(true);
        }

        Debug.Log("Waves reset to 1/20");
    }

    public void StartWave()
    {
        if (!GameManager.GameStarted)
        {
            GameManager.GameStarted = true;
            GameManager.StartTimer();
            StartCoroutine(GameManager.GameTimerCoroutine());
        }

        if (isSpawning) return; // Prevent multiple clicks
        if (waveAsset == null)
        {
            Debug.LogError("Wave Asset not assigned!");
            return;
        }
        isSpawning = true;
        spawnCoroutine = StartCoroutine(SpawnWave());
    }

    private IEnumerator SpawnWave()
    {
        nextWaveButton.gameObject.SetActive(false);
        if (currentWaveIndex >= waveAsset.enemyWaveSpawnTimers.Length)
        {
            spawnCoroutine = null;
            isSpawning = false;
            yield break;
        }
        EnemyWaveSpawnTimer currentWaveTimer = waveAsset.enemyWaveSpawnTimers[currentWaveIndex];
        foreach (EnemyWaveAmount waveAmount in currentWaveTimer.enemyWaves)
        {
            for (int i = 0; i < waveAmount.amount; i++)
            {
                enemyGenerator.SpawnEnemy(waveAmount.enemyClass);
                yield return new WaitForSeconds(1f); // Delay between individual enemy spawns
            }
        }
        yield return new WaitForSeconds(currentWaveTimer.spawnTimer); // Delay after wave completion
        if (currentWaveIndex + 1 >= waveAsset.enemyWaveSpawnTimers.Length)
        {
            StartCoroutine(WaitForAllEnemiesDefeated());
        }
        else
        {
            currentWaveIndex++;
            isSpawning = false;
            nextWaveButton.gameObject.SetActive(true);
            spawnCoroutine = null;
        }
    }

    private IEnumerator WaitForAllEnemiesDefeated()
    {
        while (GameObject.FindGameObjectsWithTag("Enemy").Length > 0)
        {
            yield return null; // Wait for the next frame
        }

        Debug.Log("All enemies defeated. You win!");
        GameManager.WonGame();
        SceneManager.LoadScene(0);
    }
}