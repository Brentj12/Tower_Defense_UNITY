using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.UI;

public class TowerPlacementSystem : MonoBehaviour
{
    public GridGenerator gridGenerator;
    public Camera arCamera;

    [Header("Tower Data")]
    public TowerClass cannonTowerData;
    public TowerClass ballistaTowerData;
    public TowerClass magicTowerData;

    [Header("Visual Indicators")]
    public GameObject selectionIndicatorPrefab;
    public GameObject obstacleRemovalIndicatorPrefab;

    [Header("Obstacle Removal")]
    [Tooltip("Cost to remove a tree or rock")]
    public int obstacleClearCost = 100;

    [Header("Sound Effects")]
    public AudioClip towerPlacementSound;
    public AudioClip towerUpgradeSound;
    public AudioClip towerSellSound;
    public AudioClip obstacleClearSound;
    [Range(0f, 1f)]
    public float placementVolume = 1f;
    [Range(0f, 1f)]
    public float upgradeVolume = 0.3f;
    [Range(0f, 1f)]
    public float sellVolume = 0.5f;
    [Range(0f, 1f)]
    public float clearVolume = 0.5f;

    private TowerClass selectedTowerData;
    private bool isPlacementMode = false;
    private bool isObstacleRemovalMode = false;
    private List<GameObject> spawnedIndicators = new List<GameObject>();
    private HashSet<Vector2Int> occupiedTiles = new HashSet<Vector2Int>();
    private AudioSource audioSource;
    private TowerSelection towerSelection;

    [Header("Tower Purchase Buttons")]
    public Button cannonButton;
    public Button ballistaButton;
    public Button magicButton;
    public Button removeObstacleButton;

    [Header("Range Indicator")]
    public Sprite rangeIndicatorSprite;

    void Start()
    {
        if (arCamera == null)
            arCamera = Camera.main;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.volume = 1f;
        audioSource.loop = false;

        towerSelection = FindFirstObjectByType<TowerSelection>();
    }

    void Update()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 touchPos = Touchscreen.current.primaryTouch.position.ReadValue();
            int touchId = Touchscreen.current.primaryTouch.touchId.ReadValue();

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touchId))
                return;

            HandleClick(touchPos);
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            HandleClick(Mouse.current.position.ReadValue());
        }

        UpdateTowerButtonStates();
        UpdateObstacleRemovalButtonState();
    }

    private void PlaySound(AudioClip clip, float volume)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip, Mathf.Clamp01(volume));
        }
    }

    public void PlayPlacementSound()
    {
        PlaySound(towerPlacementSound, placementVolume);
    }

    public void PlayUpgradeSound()
    {
        PlaySound(towerUpgradeSound, upgradeVolume);
    }

    public void PlaySellSound()
    {
        PlaySound(towerSellSound, sellVolume);
    }

    public void PlayClearSound()
    {
        PlaySound(obstacleClearSound, clearVolume);
    }

    public void SelectCannonTower()
    {
        if (isPlacementMode && selectedTowerData == cannonTowerData)
        {
            CancelPlacementAndClear();
            return;
        }

        selectedTowerData = cannonTowerData;
        isPlacementMode = true;
        isObstacleRemovalMode = false;
        towerSelection.DeselectTower();
        ShowBuildableIndicators();

        TowerButtonHighlight buttonHighlight = cannonButton.GetComponent<TowerButtonHighlight>();
        if (buttonHighlight != null)
        {
            TowerButtonHighlight.SetSelectedButton(buttonHighlight);
        }
    }

    public void SelectBallistaTower()
    {
        if (isPlacementMode && selectedTowerData == ballistaTowerData)
        {
            CancelPlacementAndClear();
            return;
        }

        selectedTowerData = ballistaTowerData;
        isPlacementMode = true;
        isObstacleRemovalMode = false;
        towerSelection.DeselectTower();
        ShowBuildableIndicators();

        TowerButtonHighlight buttonHighlight = ballistaButton.GetComponent<TowerButtonHighlight>();
        if (buttonHighlight != null)
        {
            TowerButtonHighlight.SetSelectedButton(buttonHighlight);
        }
    }

    public void SelectMagicTower()
    {
        if (isPlacementMode && selectedTowerData == magicTowerData)
        {
            CancelPlacementAndClear();
            return;
        }

        selectedTowerData = magicTowerData;
        isPlacementMode = true;
        isObstacleRemovalMode = false;
        towerSelection.DeselectTower();
        ShowBuildableIndicators();

        TowerButtonHighlight buttonHighlight = magicButton.GetComponent<TowerButtonHighlight>();
        if (buttonHighlight != null)
        {
            TowerButtonHighlight.SetSelectedButton(buttonHighlight);
        }
    }

    public void SelectObstacleRemovalMode()
    {
        Debug.Log("SelectObstacleRemovalMode called!");

        if (isObstacleRemovalMode)
        {
            CancelPlacementAndClear();
            isObstacleRemovalMode = false;
            return;
        }

        isObstacleRemovalMode = true;
        isPlacementMode = false;
        selectedTowerData = null;
        towerSelection.DeselectTower();
        ShowRemovableObstacles();
        TowerButtonHighlight.ClearSelectedButton();
    }

    public void CancelPlacement()
    {
        CancelPlacementAndClear();
    }

    void UpdateTowerButtonStates()
    {
        UpdateButton(cannonButton, cannonTowerData);
        UpdateButton(ballistaButton, ballistaTowerData);
        UpdateButton(magicButton, magicTowerData);
    }

    void UpdateObstacleRemovalButtonState()
    {
        if (removeObstacleButton == null) return;

        bool canAfford = GameManager.PlayerMoney >= obstacleClearCost;
        removeObstacleButton.interactable = canAfford;

        ColorBlock colors = removeObstacleButton.colors;
        if (canAfford)
        {
            colors.normalColor = Color.white;
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f);
        }
        else
        {
            colors.normalColor = new Color(0.8f, 0.2f, 0.2f);
            colors.disabledColor = new Color(0.5f, 0.2f, 0.2f);
        }
        removeObstacleButton.colors = colors;
    }

    void UpdateButton(Button button, TowerClass towerData)
    {
        if (button == null || towerData == null) return;

        bool canAfford = GameManager.PlayerMoney >= towerData.cost;

        button.interactable = canAfford;

        ColorBlock colors = button.colors;
        if (canAfford)
        {
            colors.normalColor = Color.white;
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f);
        }
        else
        {
            colors.normalColor = new Color(0.8f, 0.2f, 0.2f);
            colors.disabledColor = new Color(0.5f, 0.2f, 0.2f);
        }
        button.colors = colors;
    }

    void ShowBuildableIndicators()
    {
        if (selectionIndicatorPrefab == null) return;
        ClearIndicators();

        int gridSize = gridGenerator.GridSize;
        float tileSize = gridGenerator.tileSize;

        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                int tileType = gridGenerator.MapLayout[x, z];
                if (tileType == 0)
                {
                    Vector2Int tilePosition = new Vector2Int(x, z);
                    if (occupiedTiles.Contains(tilePosition))
                    {
                        continue;
                    }

                    Vector3 tileCenterLocal = new Vector3(
                        x * tileSize + tileSize * 0f,
                        0,
                        z * tileSize + tileSize * 0f
                    );
                    Vector3 worldPos = gridGenerator.gridParent.TransformPoint(tileCenterLocal);
                    worldPos += Vector3.up * 0.015f;

                    GameObject indicator = Instantiate(selectionIndicatorPrefab, worldPos, Quaternion.Euler(0, 12f, 0));
                    indicator.transform.parent = gridGenerator.gridParent;
                    spawnedIndicators.Add(indicator);
                }
            }
        }
    }

    public void CancelPlacementAndClear()
    {
        isPlacementMode = false;
        selectedTowerData = null;

        ClearIndicators();
        TowerButtonHighlight.ClearSelectedButton();
    }

    void ShowRemovableObstacles()
    {
        GameObject indicatorToUse = obstacleRemovalIndicatorPrefab != null ? obstacleRemovalIndicatorPrefab : selectionIndicatorPrefab;
        if (indicatorToUse == null) return;

        ClearIndicators();

        int gridSize = gridGenerator.GridSize;
        float tileSize = gridGenerator.tileSize;

        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                int tileType = gridGenerator.MapLayout[x, z];

                // Tile types 2, 3, 4 = trees, tile type 5 = rocks
                if (tileType == 2 || tileType == 3 || tileType == 4 || tileType == 5)
                {
                    Vector3 tileCenterLocal = new Vector3(
                        x * tileSize + tileSize * 0f,
                        0,
                        z * tileSize + tileSize * 0f
                    );
                    Vector3 worldPos = gridGenerator.gridParent.TransformPoint(tileCenterLocal);
                    worldPos += Vector3.up * 0.015f;

                    GameObject indicator = Instantiate(indicatorToUse, worldPos, Quaternion.Euler(0, 12f, 0));
                    indicator.transform.parent = gridGenerator.gridParent;
                    spawnedIndicators.Add(indicator);
                }
            }
        }
    }

    void ClearIndicators()
    {
        foreach (GameObject indicator in spawnedIndicators)
        {
            if (indicator != null)
                Destroy(indicator);
        }
        spawnedIndicators.Clear();
    }

    public void FreeTile(Vector2Int tilePosition)
    {
        if (occupiedTiles.Contains(tilePosition))
        {
            occupiedTiles.Remove(tilePosition);
            Debug.Log($"Tile ({tilePosition.x}, {tilePosition.y}) is now free!");
        }
    }

    public void ClearAllTowers()
    {
        occupiedTiles.Clear();
        Debug.Log("All tiles cleared!");
    }

    void HandleClick(Vector2 screenPos)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPos);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            // Check if we clicked a tower
            TowerCombat clickedTower = hit.collider.GetComponent<TowerCombat>();
            if (clickedTower == null)
                clickedTower = hit.collider.GetComponentInParent<TowerCombat>();

            if (clickedTower != null)
            {
                if (!isPlacementMode && !isObstacleRemovalMode)
                {
                    towerSelection.SelectTower(clickedTower);
                    return;
                }
            }

            // Obstacle removal mode
            if (isObstacleRemovalMode)
            {
                TileInfo tile = hit.collider.GetComponent<TileInfo>();

                if (tile != null)
                {
                    int tileType = gridGenerator.MapLayout[tile.gridX, tile.gridZ];

                    if (tileType == 2 || tileType == 3 || tileType == 4 || tileType == 5)
                    {
                        if (GameManager.PlayerMoney < obstacleClearCost)
                        {
                            Debug.Log($"Not enough money to clear obstacle!");
                            return;
                        }

                        GameManager.PlayerMoney -= obstacleClearCost;
                        GameManager.MoneyUsed += obstacleClearCost;

                        PlayClearSound();

                        gridGenerator.MapLayout[tile.gridX, tile.gridZ] = 0;

                        ReplaceObstacleWithGrass(tile.gridX, tile.gridZ, hit.collider.gameObject);

                        ClearIndicators();
                        isObstacleRemovalMode = false;
                    }
                    else
                    {
                        Debug.Log("Cannot remove this tile.");
                    }
                }
                return;
            }

            // Tower placement mode
            if (isPlacementMode)
            {
                TileInfo placementTile = hit.collider.GetComponent<TileInfo>();

                if (placementTile != null)
                {
                    int tileType = gridGenerator.MapLayout[placementTile.gridX, placementTile.gridZ];
                    if (tileType != 0)
                    {
                        CancelPlacementAndClear();
                        return;
                    }

                    Vector2Int tilePos = new Vector2Int(placementTile.gridX, placementTile.gridZ);
                    if (occupiedTiles.Contains(tilePos))
                    {
                        Debug.Log("Tile already used!");
                        return;
                    }

                    if (GameManager.PlayerMoney < selectedTowerData.cost)
                    {
                        Debug.Log("Not enough money!");
                        return;
                    }

                    GameManager.PlayerMoney -= selectedTowerData.cost;
                    GameManager.MoneyUsed += selectedTowerData.cost;

                    float tileSize = gridGenerator.tileSize;

                    Vector3 localCenter = new Vector3(
                        placementTile.gridX * tileSize,
                        0,
                        placementTile.gridZ * tileSize
                    );

                    Vector3 worldPos = gridGenerator.gridParent.TransformPoint(localCenter);
                    worldPos += Vector3.up * 0.02f;

                    if (towerPlacementSound != null)
                        PlayPlacementSound();

                    GameObject tower = Instantiate(
                        selectedTowerData.towerPrefab,
                        worldPos,
                        Quaternion.Euler(0, 12f, 0)
                    );

                    tower.transform.parent = gridGenerator.gridParent;
                    occupiedTiles.Add(tilePos);

                    TowerCombat combat = tower.GetComponent<TowerCombat>();
                    if (combat == null)
                        combat = tower.AddComponent<TowerCombat>();

                    combat.towerData = selectedTowerData;
                    combat.projectilePrefab = selectedTowerData.projectile;

                    if (combat.rangeIndicatorObject != null)
                        combat.rangeIndicatorObject.SetActive(false);

                    TowerSounds sounds = tower.AddComponent<TowerSounds>();
                    sounds.fireSound = selectedTowerData.fireSound;
                    sounds.hitSound = selectedTowerData.hitSound;

                    Transform turretHead = tower.transform.Find("TurretHead");
                    if (turretHead != null)
                        combat.turretHead = turretHead;

                    Transform firePoint = null;
                    if (turretHead != null)
                    {
                        firePoint = turretHead.GetComponentInChildren<Transform>().gameObject.name == "FirePoint"
                            ? turretHead.GetComponentInChildren<Transform>()
                            : turretHead.Find("FirePoint");

                        if (firePoint == null)
                        {
                            foreach (Transform child in turretHead.GetComponentsInChildren<Transform>())
                            {
                                if (child.name == "FirePoint")
                                {
                                    firePoint = child;
                                    break;
                                }
                            }
                        }
                    }

                    if (firePoint != null)
                        combat.firePoint = firePoint;

                    CancelPlacementAndClear();

                    return;
                }
                else
                {
                    CancelPlacementAndClear();
                }
            }

            if (!isPlacementMode && !isObstacleRemovalMode)
            {
                towerSelection.DeselectTower();
            }
        }
        else
        {
            if (isPlacementMode)
            {
                CancelPlacementAndClear();
            }
            else if (!isObstacleRemovalMode)
            {
                towerSelection.DeselectTower();
            }
        }
    }

    void ReplaceObstacleWithGrass(int gridX, int gridZ, GameObject oldTile)
    {
        TileTheme theme = gridGenerator.tileThemes[gridGenerator.CurrentThemeIndex];

        if (theme.grassTile == null)
        {
            Debug.LogError("No grass tile prefab found in current theme!");
            return;
        }

        Vector3 position = oldTile.transform.position;
        Quaternion rotation = Quaternion.Euler(0, 12f, 0);

        Destroy(oldTile);

        GameObject grassTile = Instantiate(theme.grassTile, position, rotation);
        grassTile.transform.parent = gridGenerator.gridParent;
        grassTile.transform.localScale = Vector3.one * (gridGenerator.tileSize * 0.95f);

        if (grassTile.GetComponent<Collider>() == null)
        {
            grassTile.AddComponent<BoxCollider>();
        }

        TileInfo info = grassTile.AddComponent<TileInfo>();
        info.gridX = gridX;
        info.gridZ = gridZ;
    }
}