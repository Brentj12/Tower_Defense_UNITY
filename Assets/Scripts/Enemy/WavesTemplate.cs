using UnityEngine;

[CreateAssetMenu(fileName = "WavesTemplate", menuName = "Scriptable Objects/Waves")]
public class WavesTemplate : ScriptableObject
{
    public EnemyWaveSpawnTimer[] enemyWaveSpawnTimers;
}

[System.Serializable]
public class EnemyWaveSpawnTimer
{
    public float spawnTimer;
    public EnemyWaveAmount[] enemyWaves;
}

[System.Serializable]
public class EnemyWaveAmount
{
    public EnemyClass enemyClass;
    public int amount;
}
