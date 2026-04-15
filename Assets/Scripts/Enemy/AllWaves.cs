using UnityEngine;

[CreateAssetMenu(fileName = "AllWaves", menuName = "Scriptable Objects/All Waves")]
public class AllWaves : WavesTemplate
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
        enemyWaveSpawnTimers = new EnemyWaveSpawnTimer[23];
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
            spawnTimer = 1.2f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv1, amount = 1 }
            }
        };

        enemyWaveSpawnTimers[2] = new EnemyWaveSpawnTimer
        {
            spawnTimer = 1.5f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 1 }
            }
        };

        enemyWaveSpawnTimers[3] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 2 },
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv1, amount = 1 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 2 }
            }
        };

        enemyWaveSpawnTimers[4] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = batLv1, amount = 3 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv1, amount = 1 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 2 }
            }
        };

        enemyWaveSpawnTimers[5] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv1, amount = 2 },
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 2 }
            }
        };

        enemyWaveSpawnTimers[6] = new EnemyWaveSpawnTimer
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

        enemyWaveSpawnTimers[7] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 3 },
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 2 }
            }
        };

        enemyWaveSpawnTimers[8] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = batLv3, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv1, amount = 1 }
            }
        };

        enemyWaveSpawnTimers[9] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = batLv3, amount = 2 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv1, amount = 1 }
            }
        };

        enemyWaveSpawnTimers[10] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv3, amount = 2 },
                new EnemyWaveAmount { enemyClass = batLv3, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv1, amount = 1 }
            }
        };

        enemyWaveSpawnTimers[11] = new EnemyWaveSpawnTimer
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

        enemyWaveSpawnTimers[12] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.2f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv3, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv3, amount = 2 }
            }
        };

        enemyWaveSpawnTimers[13] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.3f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = batLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = crabLv3, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv3, amount = 2 },
                new EnemyWaveAmount { enemyClass = batLv3, amount = 3 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 1 }
            }
        };

        enemyWaveSpawnTimers[14] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.3f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 4 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = wolfLv3, amount = 2 }
            }
        };

        enemyWaveSpawnTimers[15] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.3f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = batLv3, amount = 3 },
                new EnemyWaveAmount { enemyClass = crabLv3, amount = 4 },
                new EnemyWaveAmount { enemyClass = wolfLv3, amount = 2 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 1 }
            }
        };

        enemyWaveSpawnTimers[16] = new EnemyWaveSpawnTimer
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

        enemyWaveSpawnTimers[17] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.4f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = batLv1, amount = 4 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 4 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 2 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = crabLv3, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv3, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv3, amount = 3 }
            }
        };

        enemyWaveSpawnTimers[18] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.5f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 5 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 5 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 4 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv3, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv3, amount = 4 }
            }
        };

        enemyWaveSpawnTimers[19] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.5f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 5 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 5 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 4 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 4 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv3, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv3, amount = 5 }
            }
        };

        enemyWaveSpawnTimers[20] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.5f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 6 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 5 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 4 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 4 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 3 },
                new EnemyWaveAmount { enemyClass = wolfLv3, amount = 4 },
                new EnemyWaveAmount { enemyClass = batLv3, amount = 5 },
                new EnemyWaveAmount { enemyClass = crabLv3, amount = 4 }
            }
        };

        enemyWaveSpawnTimers[21] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.6f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 6 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 6 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 5 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 4 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 4 },
                new EnemyWaveAmount { enemyClass = wolfLv3, amount = 3 },
                new EnemyWaveAmount { enemyClass = batLv3, amount = 5 },
                new EnemyWaveAmount { enemyClass = crabLv3, amount = 5 }
            }
        };

        enemyWaveSpawnTimers[22] = new EnemyWaveSpawnTimer
        {
            spawnTimer = baseTimer - 0.6f,
            enemyWaves = new EnemyWaveAmount[]
            {
                new EnemyWaveAmount { enemyClass = crabLv1, amount = 7 },
                new EnemyWaveAmount { enemyClass = batLv1, amount = 6 },
                new EnemyWaveAmount { enemyClass = batLv2, amount = 5 },
                new EnemyWaveAmount { enemyClass = crabLv2, amount = 5 },
                new EnemyWaveAmount { enemyClass = wolfLv2, amount = 4 },
                new EnemyWaveAmount { enemyClass = wolfLv3, amount = 4 },
                new EnemyWaveAmount { enemyClass = batLv3, amount = 6 },
                new EnemyWaveAmount { enemyClass = crabLv3, amount = 6 }
            }
        };
    }
}
