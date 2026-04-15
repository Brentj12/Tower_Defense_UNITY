using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    public GameWaves gameWaves;
    public List<EnemyClass> enemies; // Can be filled from GameWaves automatically

    private void Awake()
    {
        // Auto-fill enemies list from GameWaves if empty
        if (enemies == null || enemies.Count == 0)
        {
            enemies = new List<EnemyClass>();

            void AddIfNotNull(EnemyClass e)
            {
                if (e != null && !enemies.Contains(e))
                    enemies.Add(e);
            }

            // Add all enemy prefabs from GameWaves
            AddIfNotNull(gameWaves.wolfLv1);
            AddIfNotNull(gameWaves.wolfLv2);
            AddIfNotNull(gameWaves.wolfLv3);

            AddIfNotNull(gameWaves.crabLv1);
            AddIfNotNull(gameWaves.crabLv2);
            AddIfNotNull(gameWaves.crabLv3);

            AddIfNotNull(gameWaves.batLv1);
            AddIfNotNull(gameWaves.batLv2);
            AddIfNotNull(gameWaves.batLv3);

            AddIfNotNull(gameWaves.dragon);
        }
    }

    private void Start()
    {
        print("==========Initialize Enemies==========");
        SendToFlutter.Send("Initialize Enemies");
    }

    // This method will be called from Flutter
    public void UpdateEnemyFromFlutter(string jsonData)
    {
        // jsonData should be a JSON array of monsters
        MonsterData[] monsters = JsonHelper.FromJson<MonsterData>(jsonData);

        foreach (var monster in monsters)
        {
            EnemyClass enemy = enemies.Find(e => e.id == monster.id);
            if (enemy != null)
            {
                enemy.health = monster.health;
                enemy.speed = monster.speed;
                enemy.attack = monster.attack;
                enemy.reward = monster.reward;
            }
        }

        print($"Updated {monsters.Length} enemies from Flutter.");
    }
}

// Helper classes for JSON deserialization
[System.Serializable]
public class MonsterData
{
    public string id;
    public int health;
    public float speed;
    public int attack;
    public int reward;
}

// Unity's JsonUtility does not parse JSON arrays directly
public static class JsonHelper
{
    public static T[] FromJson<T>(string json)
    {
        string newJson = "{ \"array\": " + json + "}";
        Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(newJson);
        return wrapper.array;
    }

    [System.Serializable]
    private class Wrapper<T>
    {
        public T[] array;
    }
}
