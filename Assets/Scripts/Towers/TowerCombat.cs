using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerCombat : MonoBehaviour
{
    [Header("Tower Stats")]
    public TowerClass towerData;

    [Header("Combat Settings")]
    public Transform firePoint;
    public Transform turretHead;
    public GameObject projectilePrefab;

    [Header("Range Indicator")]
    public GameObject rangeIndicatorObject;

    [Header("Upgrade System")]
    public int currentUpgradeLevel = 1;

    private float lastFireTime;
    private Transform currentTarget;

    void Start()
    {
        if (firePoint == null)
            firePoint = transform;

        UpdateRangeIndicatorSize();
    }

    void Update()
    {
        if (currentTarget == null)
        {
            FindTarget();
        }

        if (currentTarget != null)
        {
            if (currentTarget.gameObject == null)
            {
                currentTarget = null;
                return;
            }

            Vector3 rangeCenter = turretHead != null ? turretHead.position : transform.position;
            float distanceToTarget = Vector3.Distance(rangeCenter, currentTarget.position);

            if (distanceToTarget > GetCurrentRange())
            {
                currentTarget = null;
                return;
            }

            RotateTowardsTarget();

            if (Time.time >= lastFireTime + (1f / GetCurrentFireRate()))
            {
                Fire();
                lastFireTime = Time.time;
            }
        }
    }

    void FindTarget()
    {
        EnemyMovement[] enemies = GameObject.FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None);
        Transform closestEnemy = null;
        float closestDistance = GetCurrentRange();

        Vector3 rangeCenter = turretHead != null ? turretHead.position : transform.position;

        foreach (EnemyMovement enemy in enemies)
        {
            if (enemy != null)
            {
                float distance = Vector3.Distance(rangeCenter, enemy.transform.position);

                if (distance <= GetCurrentRange() && distance < closestDistance)
                {
                    closestDistance = distance;
                    closestEnemy = enemy.transform;
                }
            }
        }

        currentTarget = closestEnemy;
    }

    void RotateTowardsTarget()
    {
        if (currentTarget == null || currentTarget.gameObject == null)
        {
            currentTarget = null;
            return;
        }

        Vector3 direction = (currentTarget.position - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);

            if (turretHead != null)
            {
                Vector3 originalLocalPosition = turretHead.localPosition;
                turretHead.rotation = Quaternion.Slerp(turretHead.rotation, lookRotation, Time.deltaTime * 5f);
                turretHead.localPosition = originalLocalPosition;
            }
            else
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
            }
        }
    }

    void Fire()
    {
        if (currentTarget == null || currentTarget.gameObject == null)
        {
            currentTarget = null;
            return;
        }

        if (projectilePrefab != null && currentTarget != null)
        {
            TowerSounds sounds = GetComponent<TowerSounds>();
            if (sounds != null)
                sounds.PlayFireSound();

            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            Projectile projScript = projectile.GetComponent<Projectile>();
            if (projScript != null)
            {
                projScript.Initialize(
                    currentTarget,
                    GetCurrentDamage(),
                    GetCurrentSplash(),
                    GetCurrentSlow(),
                    GetCurrentSlowDuration()
                );


                float timeToHit = Vector3.Distance(firePoint.position, currentTarget.position) / projScript.speed;
                StartCoroutine(PlayHitSoundDelayed(timeToHit));
            }

        }
        else
        {
            TowerSounds sounds = GetComponent<TowerSounds>();
            if (sounds != null)
            {
                sounds.PlayFireSound();
                sounds.PlayHitSound();
            }

            EnemyHealth enemyHealth = currentTarget.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(GetCurrentDamage());
            }
        }
    }

    private IEnumerator PlayHitSoundDelayed(float delay)
    {
        yield return new WaitForSeconds(delay);
        TowerSounds sounds = GetComponent<TowerSounds>();
        if (sounds != null)
            sounds.PlayHitSound();
    }

    void OnDrawGizmos()
    {
        if (towerData != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, GetCurrentRange());
        }
    }

    public void ShowRangeIndicator(bool show)
    {
        if (rangeIndicatorObject != null)
        {
            rangeIndicatorObject.SetActive(show);
        }
    }

    public int GetCurrentDamage()
    {
        return towerData.damage + Mathf.RoundToInt(towerData.damageIncreasePerLevel * (currentUpgradeLevel - 1));
    }

    public float GetCurrentRange()
    {
        return towerData.range + (towerData.rangeIncreasePerLevel * (currentUpgradeLevel - 1));
    }

    public float GetCurrentFireRate()
    {
        return towerData.fireRate + (towerData.fireRateIncreasePerLevel * (currentUpgradeLevel - 1));
    }

    public float GetCurrentSplash()
    {
        return towerData.baseSplash * Mathf.Pow(towerData.splashMultiplierPerLevel, currentUpgradeLevel - 1);
    }

    public float GetCurrentSlow()
    {
        return towerData.baseSlow * Mathf.Pow(towerData.slowMultiplierPerLevel, currentUpgradeLevel - 1);
    }

    public float GetCurrentSlowDuration()
    {
        return towerData.baseSlowDuration * Mathf.Pow(towerData.slowDurationMultiplierPerLevel, currentUpgradeLevel - 1);
    }


    public bool UpgradeTower()
    {
        if (currentUpgradeLevel >= towerData.maxUpgradeLevel)
        {
            Debug.Log("Tower is already at max level!");
            return false;
        }

        int upgradeCost = towerData.GetUpgradeCost(currentUpgradeLevel);

        if (GameManager.PlayerMoney < upgradeCost)
        {
            Debug.Log("Not enough money to upgrade!");
            return false;
        }

        GameManager.PlayerMoney -= upgradeCost;
        currentUpgradeLevel++;

        Debug.Log($"Tower upgraded to level {currentUpgradeLevel}! Damage: {GetCurrentDamage()}, Fire Rate: {GetCurrentFireRate()}");

        TowerPlacementSystem placementSystem = FindFirstObjectByType<TowerPlacementSystem>();
        if (placementSystem != null)
        {
            placementSystem.PlayUpgradeSound();
        }

        SwapTowerModel();

        if (rangeIndicatorObject != null && rangeIndicatorObject.activeSelf && towerData.rangeIncreasePerLevel > 0)
        {
            UpdateRangeIndicatorSize();
        }

        return true;
    }

    void SwapTowerModel()
    {
        GameObject newPrefab = null;

        switch (currentUpgradeLevel)
        {
            case 2:
                newPrefab = towerData.level2Prefab;
                break;
            case 3:
                newPrefab = towerData.level3Prefab;
                break;
        }

        if (newPrefab == null)
        {
            Debug.LogWarning($"No prefab assigned for level {currentUpgradeLevel}!");
            return;
        }

        Debug.Log($"Swapping Base to level {currentUpgradeLevel} prefab: {newPrefab.name}");

        if (turretHead == null)
        {
            Debug.LogWarning("No turretHead found to preserve!");
            return;
        }

        Transform oldBase = transform.Find("Base");
        if (oldBase != null)
            Destroy(oldBase.gameObject);

        GameObject tempInstance = Instantiate(newPrefab);

        Transform newBase = tempInstance.transform.Find("Base");
        if (newBase != null)
        {
            newBase.SetParent(transform, false);
            newBase.localPosition = Vector3.zero;
            newBase.localRotation = Quaternion.identity;
        }
        else
        {
            Debug.LogWarning("New prefab has no 'Base' object!");
        }

        Destroy(tempInstance);

        Debug.Log("Base model swapped successfully, TurretHead preserved!");

        if (firePoint == null)
        {
            firePoint = FindFirePointRecursive(turretHead);
        }
    }

    Transform FindFirePointRecursive(Transform parent)
    {
        if (parent.name == "FirePoint")
            return parent;

        Transform directChild = parent.Find("FirePoint");
        if (directChild != null)
            return directChild;

        foreach (Transform child in parent)
        {
            Transform found = FindFirePointRecursive(child);
            if (found != null)
                return found;
        }

        return null;
    }

    void UpdateRangeIndicatorSize()
    {
        if (rangeIndicatorObject != null && towerData != null)
        {
            float range = GetCurrentRange();
            float diameter = range * 2f;
            float worldScale = 3.5f;

            rangeIndicatorObject.transform.localScale = new Vector3(
                diameter * worldScale,
                diameter * worldScale,
                1f
            );
        }
    }

}