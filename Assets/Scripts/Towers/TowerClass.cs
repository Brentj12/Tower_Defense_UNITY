using UnityEngine;

[CreateAssetMenu(fileName = "TowerClass", menuName = "Scriptable Objects/Tower")]
public class TowerClass : ScriptableObject
{
    public GameObject towerPrefab;
    public int cost;
    public float range;
    public float fireRate;
    public int damage;

    public AudioClip fireSound;
    public AudioClip hitSound;
    public GameObject projectile;
    public string towerName;

    [Header("Effect Settings")]
    public float baseSplash = 0.5f;
    public float splashMultiplierPerLevel = 1.2f; 

    public float baseSlow = 0.2f;
    public float slowMultiplierPerLevel = 1.1f; 

    public float baseSlowDuration = 1.5f;
    public float slowDurationMultiplierPerLevel = 1.05f; 


    [Header("Upgrade Settings")]
    public int maxUpgradeLevel = 3;
    public float upgradeCostMultiplier = 1.5f;
    public float damageIncreasePerLevel = 5f;
    public float rangeIncreasePerLevel = 0f;
    public float fireRateIncreasePerLevel = 0f;

    [Header("Visual Upgrades")]
    public GameObject level2Prefab; 
    public GameObject level3Prefab;

    public int GetUpgradeCost(int currentLevel)
    {
        if (currentLevel >= maxUpgradeLevel)
            return 0;

        return Mathf.RoundToInt(cost * Mathf.Pow(upgradeCostMultiplier, currentLevel));
    }
}