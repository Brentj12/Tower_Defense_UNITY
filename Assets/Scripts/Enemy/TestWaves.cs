using UnityEngine;

[CreateAssetMenu(fileName = "TestWaves", menuName = "Scriptable Objects/Test Waves")]
public class TestWaves : WavesTemplate
{
    [Header("Enemy Prefabs")]
    public EnemyClass dragon;

    public EnemyClass wolfLv1;
    public EnemyClass wolfLv2;
    public EnemyClass wolfLv3;

    public EnemyClass crabLv1;
    public EnemyClass crabLv2;
    public EnemyClass crabLv3;

    public EnemyClass batLv1;
    public EnemyClass batLv2;
    public EnemyClass batLv3;

    private void OnEnable()
    {
        enemyWaveSpawnTimers = new EnemyWaveSpawnTimer[5];
        float baseTimer = 1.5f;

        enemyWaveSpawnTimers[0] = new EnemyWaveSpawnTimer
        {
            spawnTimer = 1f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 2 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv1, amount = 1 }
            }
        };

        enemyWaveSpawnTimers[1] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = batLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 1 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 3 },
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 2 }
            }
        };

        enemyWaveSpawnTimers[2] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.2f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = batLv3, amount = 3 },
                new EnemyWaveAmount { enemyClass = crabLv3, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv1, amount = 1 }
            }
        };

        enemyWaveSpawnTimers[3] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.4f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 4 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 4 },
                new EnemyWaveAmount { enemyClass = wolfLv1, amount = 2 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = batLv3, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv3, amount = 2 }
            }
        };

        enemyWaveSpawnTimers[4] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.6f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 6 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 6 },
                new EnemyWaveAmount { enemyClass = dragon, amount = 1 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 4 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 4 },
                new EnemyWaveAmount { enemyClass = wolfLv3, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv3, amount = 5 },
                new EnemyWaveAmount { enemyClass = crabLv3, amount = 5 }
            }
        };
    }
}
