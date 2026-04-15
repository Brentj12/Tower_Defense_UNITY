using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TowerSelection : MonoBehaviour
{
    private TowerCombat selectedTower;

    [Header("Upgrade UI")]
    public GameObject upgradePanel;
    public TextMeshProUGUI upgradeButtonText;

    [Header("Sell UI")]
    public Button sellButton;
    public TextMeshProUGUI sellButtonText;

    [Header("Tower Stat Text References")]
    public TextMeshProUGUI cannonStatsText;
    public TextMeshProUGUI ballistaStatsText;
    public TextMeshProUGUI magicStatsText;

    [Header("Tower Cost Text References")]
    public TextMeshProUGUI cannonCostText;
    public TextMeshProUGUI ballistaCostText;
    public TextMeshProUGUI magicCostText;

    private int lastKnownMoney = 0;
    private TextMeshProUGUI currentStatsText;
    private TextMeshProUGUI currentCostText;
    private Color originalTextColor = Color.white;
    private Color upgradePreviewColor = Color.green;
    private Color defaultCostColor = new Color(0.98f, 0.91f, 0.45f); // #FBE774

    void Start()
    {
        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        Button button = upgradePanel.GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnUpgradeClicked);
        }

        if (sellButton != null)
        {
            sellButton.onClick.AddListener(OnSellClicked);
            // Initialize sell button as grayed out with "?"
            if (sellButtonText != null)
            {
                sellButtonText.text = "?";
            }
            Image sellButtonImage = sellButton.GetComponent<Image>();
            if (sellButtonImage != null)
            {
                Color grayedColor = sellButtonImage.color;
                grayedColor.a = 0.7f;
                sellButtonImage.color = grayedColor;
            }
            sellButton.interactable = false;
        }

        // Store original text colors
        if (cannonStatsText != null)
            originalTextColor = cannonStatsText.color;
        else if (ballistaStatsText != null)
            originalTextColor = ballistaStatsText.color;
        else if (magicStatsText != null)
            originalTextColor = magicStatsText.color;

        // Initialize all tower buttons to show level 1 stats
        ResetAllTowerButtonsToLevelOne();
    }

    void Update()
    {
        if (upgradePanel != null && upgradePanel.activeSelf && selectedTower != null)
        {
            if (GameManager.PlayerMoney != lastKnownMoney)
            {
                lastKnownMoney = GameManager.PlayerMoney;
                UpdateUpgradeUI();
            }
        }
    }

    public void SelectTower(TowerCombat tower)
    {
        Debug.Log($"SelectTower called on: {tower.name}");

        if (selectedTower == tower)
        {
            DeselectTower();
            return;
        }

        DeselectTower();

        selectedTower = tower;
        selectedTower.ShowRangeIndicator(true);

        // Determine which stat text and cost text to use based on tower name
        currentStatsText = GetStatsTextForTower(tower.towerData.towerName);
        currentCostText = GetCostTextForTower(tower.towerData.towerName);

        if (upgradePanel != null)
        {
            upgradePanel.SetActive(true);
            lastKnownMoney = GameManager.PlayerMoney;
            UpdateUpgradeUI();
        }

        if (sellButton != null)
        {
            UpdateSellUI();
        }

        // Update tower button stats and cost to show next level preview
        UpdateTowerButtonStatsToNextLevel();
        UpdateTowerButtonCostToNextLevel();
    }

    public void DeselectTower()
    {
        if (selectedTower != null)
        {
            selectedTower.ShowRangeIndicator(false);
        }

        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        // Reset the previously selected tower's button stats and cost back to level 1
        if (currentStatsText != null && selectedTower != null)
        {
            ResetTowerButtonToLevelOne(currentStatsText, currentCostText, selectedTower.towerData);
        }

        selectedTower = null;
        currentStatsText = null;
        currentCostText = null;

        // Reset sell button to grayed out state with "?"
        if (sellButton != null)
        {
            if (sellButtonText != null)
            {
                sellButtonText.text = "?";
            }
            Image sellButtonImage = sellButton.GetComponent<Image>();
            if (sellButtonImage != null)
            {
                Color grayedColor = sellButtonImage.color;
                grayedColor.a = 0.7f;
                sellButtonImage.color = grayedColor;
            }
            sellButton.interactable = false;
        }
    }

    TextMeshProUGUI GetStatsTextForTower(string towerName)
    {
        // Match based on tower name
        if (towerName.ToLower().Contains("cannon"))
            return cannonStatsText;
        else if (towerName.ToLower().Contains("ballista"))
            return ballistaStatsText;
        else if (towerName.ToLower().Contains("magic"))
            return magicStatsText;

        return null;
    }

    TextMeshProUGUI GetCostTextForTower(string towerName)
    {
        // Match based on tower name
        if (towerName.ToLower().Contains("cannon"))
            return cannonCostText;
        else if (towerName.ToLower().Contains("ballista"))
            return ballistaCostText;
        else if (towerName.ToLower().Contains("magic"))
            return magicCostText;

        return null;
    }

    void ResetAllTowerButtonsToLevelOne()
    {
        // Get the TowerPlacementSystem to access tower data
        TowerPlacementSystem placementSystem = FindFirstObjectByType<TowerPlacementSystem>();
        if (placementSystem == null) return;

        if (cannonStatsText != null && placementSystem.cannonTowerData != null)
            ResetTowerButtonToLevelOne(cannonStatsText, cannonCostText, placementSystem.cannonTowerData);

        if (ballistaStatsText != null && placementSystem.ballistaTowerData != null)
            ResetTowerButtonToLevelOne(ballistaStatsText, ballistaCostText, placementSystem.ballistaTowerData);

        if (magicStatsText != null && placementSystem.magicTowerData != null)
            ResetTowerButtonToLevelOne(magicStatsText, magicCostText, placementSystem.magicTowerData);
    }

    void ResetTowerButtonToLevelOne(TextMeshProUGUI statsText, TextMeshProUGUI costText, TowerClass towerData)
    {
        if (statsText == null || towerData == null) return;

        // Calculate level 1 stats (which are just the base stats from TowerClass)
        int damage = towerData.damage;
        float range = towerData.range * 100;
        float speed = towerData.fireRate * 100;
        float splash = towerData.baseSplash * 100;
        float slow = towerData.baseSlow * 100;
        float duration = towerData.baseSlowDuration;

        if (towerData.towerName.ToLower().Contains("cannon"))
        {
            statsText.text = $"Damage: {damage}  Splash: {splash:F0}\nRange:  {range:F0}\nSpeed: {speed:F0}";
        }
        else if (towerData.towerName.ToLower().Contains("ballista"))
        {
            statsText.text = $"Damage: {damage}\nRange:  {range:F0}\nSpeed: {speed:F0}";
        }
        else if (towerData.towerName.ToLower().Contains("magic"))
        {
            statsText.text = $"Damage: {damage}  Slow: {slow:F0}%\nRange:  {range:F0}  Dur.: {duration:F1}s\nSpeed: {speed:F0}";
        }

        statsText.color = originalTextColor;

        // Reset cost to base cost (level 1) with yellow color
        if (costText != null)
        {
            costText.text = $"{towerData.cost}";
            costText.color = defaultCostColor;
        }
    }

    void UpdateTowerButtonStatsToNextLevel()
    {
        if (selectedTower == null || selectedTower.towerData == null || currentStatsText == null)
            return;

        TowerClass data = selectedTower.towerData;
        int currentLevel = selectedTower.currentUpgradeLevel;
        int maxLevel = data.maxUpgradeLevel;
        bool canUpgrade = currentLevel < maxLevel;

        int levelToShow;
        if (!canUpgrade)
        {
            // At max level, show current (max) stats in green
            levelToShow = currentLevel;
        }
        else
        {
            // Show next level stats
            levelToShow = currentLevel + 1;
        }

        // Calculate stats for the level to show
        int damage = data.damage + Mathf.RoundToInt(data.damageIncreasePerLevel * (levelToShow - 1));
        float range = (data.range + (data.rangeIncreasePerLevel * (levelToShow - 1))) * 100;
        float speed = (data.fireRate + (data.fireRateIncreasePerLevel * (levelToShow - 1))) * 100;
        float splash = (data.baseSplash * Mathf.Pow(data.splashMultiplierPerLevel, levelToShow - 1)) * 100;
        float slow = (data.baseSlow * Mathf.Pow(data.slowMultiplierPerLevel, levelToShow - 1)) * 100;
        float duration = data.baseSlowDuration * Mathf.Pow(data.slowDurationMultiplierPerLevel, levelToShow - 1);

        // Format based on tower type
        if (data.towerName.ToLower().Contains("cannon"))
        {
            currentStatsText.text = $"Damage: {damage}  Splash: {splash:F0}\nRange:  {range:F0}\nSpeed: {speed:F0}";
        }
        else if (data.towerName.ToLower().Contains("ballista"))
        {
            currentStatsText.text = $"Damage: {damage}\nRange:  {range:F0}\nSpeed: {speed:F0}";
        }
        else if (data.towerName.ToLower().Contains("magic"))
        {
            currentStatsText.text = $"Damage: {damage}  Slow: {slow:F0}%\nRange:  {range:F0}  Dur.: {duration:F1}s\nSpeed: {speed:F0}";
        }

        currentStatsText.color = upgradePreviewColor;
    }

    void UpdateTowerButtonCostToNextLevel()
    {
        if (selectedTower == null || selectedTower.towerData == null || currentCostText == null)
            return;

        TowerClass data = selectedTower.towerData;
        int currentLevel = selectedTower.currentUpgradeLevel;
        int maxLevel = data.maxUpgradeLevel;
        bool canUpgrade = currentLevel < maxLevel;

        if (!canUpgrade)
        {
            // If at max level, show base cost in green (to match stats)
            currentCostText.text = $"{data.cost}";
            currentCostText.color = Color.green;
            return;
        }

        // Show upgrade cost in green
        int upgradeCost = data.GetUpgradeCost(currentLevel);
        currentCostText.text = $"{upgradeCost}";
        currentCostText.color = Color.green;
    }

    void UpdateUpgradeUI()
    {
        if (selectedTower == null || selectedTower.towerData == null) return;

        TowerClass data = selectedTower.towerData;
        int currentLevel = selectedTower.currentUpgradeLevel;
        int maxLevel = data.maxUpgradeLevel;
        bool canUpgrade = currentLevel < maxLevel;
        int upgradeCost = data.GetUpgradeCost(currentLevel);
        bool hasEnoughMoney = GameManager.PlayerMoney >= upgradeCost;

        Button button = upgradePanel.GetComponent<Button>();

        // Update upgrade button text 
        if (upgradeButtonText != null)
        {
            if (canUpgrade)
            {
                upgradeButtonText.text = $"Level {currentLevel} → {currentLevel + 1}";
                upgradeButtonText.color = new Color(0.44f, 0.35f, 0.52f); // #705984
            }
            else
            {
                upgradeButtonText.text = $"Level {currentLevel} (MAX)";
                upgradeButtonText.color = new Color(0.44f, 0.35f, 0.52f); // #705984
            }
        }

        if (button != null)
        {
            Image buttonImage = button.GetComponent<Image>();

            if (!canUpgrade)
            {
                buttonImage.color = new Color(1f, 0.84f, 0f);
                button.interactable = false;
            }
            else if (!hasEnoughMoney)
            {
                buttonImage.color = new Color(0.8f, 0.2f, 0.2f);
                button.interactable = false;
            }
            else
            {
                buttonImage.color = Color.white;
                button.interactable = true;
            }
        }
    }

    void OnUpgradeClicked()
    {
        if (selectedTower != null && selectedTower.UpgradeTower())
        {
            lastKnownMoney = GameManager.PlayerMoney;
            GameManager.MoneyUsed += selectedTower.towerData.GetUpgradeCost(selectedTower.currentUpgradeLevel);
            UpdateUpgradeUI();
            UpdateSellUI();

            UpdateTowerButtonStatsToNextLevel();
            UpdateTowerButtonCostToNextLevel();
        }
    }

    void UpdateSellUI()
    {
        if (selectedTower == null || selectedTower.towerData == null || sellButtonText == null) return;

        int sellValue = CalculateSellValue();
        sellButtonText.text = $"{sellValue}";

        if (sellButton != null)
        {
            Image sellButtonImage = sellButton.GetComponent<Image>();
            if (sellButtonImage != null)
            {
                Color normalColor = sellButtonImage.color;
                normalColor.a = 1f; // Full opacity
                sellButtonImage.color = normalColor;
            }
            sellButton.interactable = true;
        }
    }

    int CalculateSellValue()
    {
        if (selectedTower == null || selectedTower.towerData == null) return 0;

        TowerClass data = selectedTower.towerData;
        int totalValue = data.cost; // Base cost

        // Add half the cost of each upgrade
        for (int level = 1; level < selectedTower.currentUpgradeLevel; level++)
        {
            totalValue += data.GetUpgradeCost(level);
        }

        // Return half of total investment
        return Mathf.RoundToInt(totalValue * 0.5f);
    }

    void OnSellClicked()
    {
        if (selectedTower == null) return;

        int sellValue = CalculateSellValue();
        GameManager.PlayerMoney += sellValue;

        // Play sell sound
        TowerPlacementSystem placementSystem = FindFirstObjectByType<TowerPlacementSystem>();
        if (placementSystem != null)
        {
            placementSystem.PlaySellSound();
        }

        // Free up the tile
        Vector3 towerWorldPos = selectedTower.transform.position;
        GridGenerator gridGenerator = FindFirstObjectByType<GridGenerator>();
        if (gridGenerator != null)
        {
            Vector3 localPos = gridGenerator.gridParent.InverseTransformPoint(towerWorldPos);
            int gridX = Mathf.RoundToInt(localPos.x / gridGenerator.tileSize);
            int gridZ = Mathf.RoundToInt(localPos.z / gridGenerator.tileSize);

            if (placementSystem != null)
            {
                placementSystem.FreeTile(new Vector2Int(gridX, gridZ));
            }
        }

        // Destroy the tower
        GameObject towerObject = selectedTower.gameObject;
        DeselectTower();
        Destroy(towerObject);
    }
}