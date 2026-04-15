using UnityEngine;
using System.Collections;
using System.Threading.Tasks;

public static class GameManager
{
    public static int CastleHealth = 50;
    public static int PlayerMoney = 100;

    private static int startingHealth;
    private static int startingMoney = 100;
    private static bool initialized = false;

    public static int MoneyUsed = 0;
    public static int TimeSpend = 0;
    public static bool GameWon = false;
    public static bool GameStarted = false;
    public static int MapIndex = 0;

    public static string PlayerId = "";
    public static string PlayerNickname = "";
    public static int PlayerTimeSpendHighscore = 0;
    public static int PlayerMoneyUsedHighscore = 0;

    public static void StartGame()
    {
        ResetGameStats();
        SendToFlutter.Send("Start Game");
        InitializeHealthBar();
    }

    public static void ResetGameStats()
    {
        MoneyUsed = 0;
        TimeSpend = 0;
        GameStarted = false;
        PlayerMoney = startingMoney;
        CastleHealth = startingHealth;
    }

    public static void StartTimer()
    {
        TimeSpend = 0;
        GameWon = false;
    }

    public static IEnumerator GameTimerCoroutine()
    {
        while (!GameWon)
        {
            yield return new WaitForSeconds(1);
            TimeSpend += 1;
        }
    }

    public static void InitializeHealthBar()
    {
        // Store the starting values the first time
        if (!initialized)
        {
            startingHealth = CastleHealth;
            initialized = true;
        }

        HealthBar healthBar = GameObject.FindFirstObjectByType<HealthBar>();
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(startingHealth);
        }
    }

    public static void TakeDamage(int damage)
    {
        CastleHealth -= damage;
        Debug.Log($"Castle Health: {CastleHealth}");

        if (CastleHealth <= 0)
        {
            Debug.Log("Game Over");
            LostGame();
        }
    }

    public static async void LostGame()
    {
        GameWon = false;
        EvaluateAndSendScore();
        await ResetGameAsync();
    }

    public static async void WonGame()
    {
        GameWon = true;
        EvaluateAndSendScore();
        await ResetGameAsync();
    }

    public static void EvaluateAndSendScore()
    {
        // MoneyUsed and TimeSpend are tracked by your game
        bool timeIsBetter = TimeSpend < PlayerTimeSpendHighscore || PlayerTimeSpendHighscore == 0;
        bool moneyIsBetter = MoneyUsed < PlayerMoneyUsedHighscore || PlayerMoneyUsedHighscore == 0; 

        // Build result object
        ScoreResult result = new ScoreResult
        {
            playerId = PlayerId,
            nickname = PlayerNickname,
            timeSpent = TimeSpend,
            timeHighscoreBeaten = timeIsBetter,
            moneyUsed = MoneyUsed,
            moneyHighscoreBeaten = moneyIsBetter,
            gameWon = GameWon,
            mapIndex = MapIndex
        };

        string json = JsonUtility.ToJson(result);

        Debug.Log("Sending game result to Flutter: " + json);

        SendToFlutter.Send(json);
    }

    private static async Task ResetGameAsync()
    {
        Debug.Log("Starting reset...");

        // Stop waves
        WaveManager waveManager = GameObject.FindFirstObjectByType<WaveManager>();
        waveManager?.ResetWaves();

        // Destroy enemies
        foreach (var enemy in GameObject.FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None))
        {
            if (enemy != null)
                GameObject.Destroy(enemy.gameObject);
        }

        // Destroy towers
        foreach (var tower in GameObject.FindObjectsByType<TowerCombat>(FindObjectsSortMode.None))
        {
            if (tower != null)
                GameObject.Destroy(tower.gameObject);
        }

        // Clear placement system
        TowerPlacementSystem placementSystem = GameObject.FindFirstObjectByType<TowerPlacementSystem>();
        placementSystem?.ClearAllTowers();

        // Deselect tower
        TowerSelection towerSelection = GameObject.FindFirstObjectByType<TowerSelection>();
        towerSelection?.DeselectTower();

        // Wait one frame
        await Task.Yield();

        ResetGameStats();
        InitializeHealthBar();

        Debug.Log("Game Reset Complete");
    }
}

[System.Serializable]
public class ScoreResult
{
    public string playerId;
    public string nickname;
    public int timeSpent;
    public bool timeHighscoreBeaten;
    public int moneyUsed;
    public bool moneyHighscoreBeaten;
    public bool gameWon;
    public int mapIndex;
}