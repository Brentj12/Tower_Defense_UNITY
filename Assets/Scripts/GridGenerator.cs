using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class TileTheme
{
    public string themeName = "Default";

    [Header("Tile Prefabs")]
    public GameObject grassTile;
    public GameObject treeTile;
    public GameObject doubleTreeTile;
    public GameObject quadTreeTile;
    public GameObject rockTile;

    [Header("Path Prefabs")]
    public GameObject pathStraight;
    public GameObject pathCorner;
    public GameObject pathTJunction;  // Can be null for themes without it
    public GameObject pathCross;
    public GameObject spawnPoint;
    public GameObject endPoint;
    public GameObject bridgeTile;

    [Header("River Prefabs")]
    public GameObject riverStraight;
    public GameObject riverCorner;
}

public class GridGenerator : DefaultObserverEventHandler
{
    [Header("Tile Themes")]
    [Tooltip("Different tile sets (Forest, Snow, Desert, etc.)")]
    public List<TileTheme> tileThemes = new List<TileTheme>();

    private int activeThemeIndex = 0;

    [Header("Map Selection")]
    [Tooltip("List of all available map layouts")]
    public List<MapLayout> mapLayouts;

    [Tooltip("Which map to load (1 = first map, 2 = second map, etc.)")]
    public int currentMapNumber = 1;

    [Header("Grid Settings")]
    public Transform gridParent;
    public float tileSize = 0.066f;

    [Header("Spawn Animation")]
    public bool useSpawnAnimation = true;
    public float animationDuration = 0.5f;
    public float animationHeight = 0.3f;
    public float staggerDelay = 0.02f;

    [Header("UI Reference")]
    public Canvas uiCanvas;

    [Header("Enemy settings")]
    [Tooltip("Vertical offset applied to enemy spawn points so they don't clip into tiles.")]
    public float enemyHover = 0.02f;

    private int[,] mapLayout;
    private int gridSize = 15;

    public int[,] MapLayout => mapLayout;
    public int GridSize => gridSize;

    public int CurrentThemeIndex => activeThemeIndex;

    public List<Vector3> worldPathPoints = new();
    private Vector3[,] tilePositions;
    private float gridBaseY = float.NaN;

    protected override void Start()
    {
        // Hide Canvas initially
        if (uiCanvas != null)
        {
            Debug.Log("Canvas found, hiding it");
            uiCanvas.gameObject.SetActive(false);

        }

        LoadMap(GameManager.MapIndex);  // TO TEST IN UNITY

    }

    public void LoadMapFromFlutter(string jsonData)
    {
        try
        {
            var data = JsonUtility.FromJson<MapDataFromFlutter>(jsonData);

            // Set the current map number
            currentMapNumber = data.mapNumber;
            GameManager.MapIndex = data.mapNumber;

            // Load the map data (but don't spawn yet)
            LoadMap(data.mapNumber);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load map from Flutter: {e.Message}");
        }
    }

    [System.Serializable]
    public class MapDataFromFlutter
    {
        public int mapNumber;
        public int themeIndex;
        public string mapName;
    }

    private TileTheme GetCurrentTheme()
    {
        if (tileThemes == null || tileThemes.Count == 0)
        {
            Debug.LogError("No tile themes assigned!");
            return null;
        }

        if (activeThemeIndex < 0 || activeThemeIndex >= tileThemes.Count)
        {
            Debug.LogWarning($"Theme index {activeThemeIndex} out of range. Using first theme.");
            activeThemeIndex = 0;
        }

        return tileThemes[activeThemeIndex];
    }

    protected override void OnTrackingFound()
    {
        GameManager.StartGame();
        base.OnTrackingFound();
        SpawnAt(transform);
    }

    public void LoadMap(int mapNumber)
    {
        if (mapLayouts == null || mapLayouts.Count == 0)
        {
            Debug.LogError("No map layouts assigned! Add MapLayout assets to the list.");
            return;
        }

        // Find the map with matching number
        MapLayout selectedMap = mapLayouts.Find(m => m.mapNumber == mapNumber);

        if (selectedMap == null)
        {
            Debug.LogError($"Map {mapNumber} not found! Loading first map instead.");
            selectedMap = mapLayouts[0];
        }

        // Get the 2D array from the map
        mapLayout = selectedMap.GetMapLayout();
        gridSize = selectedMap.gridSize;

        activeThemeIndex = selectedMap.themeIndex;

        Debug.Log($"Loaded {selectedMap.mapName} (Map {selectedMap.mapNumber}) with theme index {activeThemeIndex}");
    }

    public List<Vector3> GetImportantPoints()
    {
        List<Vector3> points = new List<Vector3>();

        Vector2Int start = FindTile(6); // spawn point
        if (start == new Vector2Int(-1, -1))
            return points;

        Vector2Int[] directions = new Vector2Int[]
        {
            new Vector2Int(0, 1),
            new Vector2Int(1, 0),
            new Vector2Int(0, -1),
            new Vector2Int(-1, 0)
        };

        Vector2Int current = start;
        Vector2Int prev = new Vector2Int(-999, -999);
        Vector2Int direction = Vector2Int.zero;

        while (true)
        {
            Vector3 worldPos;
            if (tilePositions != null && IsInsideGrid(current))
            {
                worldPos = tilePositions[current.x, current.y];
            }
            else
            {
                worldPos = gridParent.TransformPoint(new Vector3(current.x * tileSize, 0, current.y * tileSize));

                if (!float.IsNaN(gridBaseY))
                    worldPos.y = gridBaseY;
            }

            int tileType = mapLayout[current.x, current.y];

            if (tileType == 9 && Mathf.Approximately(worldPos.y, gridBaseY))
                worldPos.y += 0.008f;
            if (tileType == 8 && Mathf.Approximately(worldPos.y, gridBaseY))
                worldPos.y += 0.004f;

            worldPos.y += enemyHover;

            points.Add(worldPos);

            if (tileType == 7)
                break;

            bool foundNext = false;
            Vector2Int next = Vector2Int.zero;

            if (prev.x != -999)
                direction = current - prev;

            if (direction != Vector2Int.zero)
            {
                Vector2Int straight = current + direction;
                if (IsInsideGrid(straight))
                {
                    int straightTile = mapLayout[straight.x, straight.y];
                    if (straightTile == 1 || straightTile == 7 || straightTile == 9)
                    {
                        next = straight;
                        foundNext = true;
                    }
                }
            }

            if (!foundNext)
            {
                foreach (var dir in directions)
                {
                    Vector2Int candidate = current + dir;
                    if (candidate == prev) continue;

                    if (IsInsideGrid(candidate))
                    {
                        int tile = mapLayout[candidate.x, candidate.y];
                        if (tile == 1 || tile == 7 || tile == 9)
                        {
                            next = candidate;
                            foundNext = true;
                            break;
                        }
                    }
                }
            }

            if (!foundNext)
                break;

            prev = current;
            current = next;
        }

        worldPathPoints = points;
        return points;
    }

    Vector2Int FindTile(int tileValue)
    {
        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                if (mapLayout[x, z] == tileValue)
                    return new Vector2Int(x, z);
            }
        }
        return new Vector2Int(-1, -1);
    }

    bool IsInsideGrid(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < gridSize && pos.y >= 0 && pos.y < gridSize;
    }

    public void SpawnGrid()
    {
        if (mapLayout == null)
        {
            Debug.LogError("No map loaded!");
            return;
        }

        TileTheme theme = GetCurrentTheme();
        if (theme == null)
        {
            Debug.LogError("No theme available!");
            return;
        }

        tilePositions = new Vector3[gridSize, gridSize];
        gridBaseY = float.NaN;

        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                Vector3 localPos = new Vector3(x * tileSize, 0, z * tileSize);
                Vector3 targetPos = gridParent.TransformPoint(localPos);

                if (float.IsNaN(gridBaseY))
                    gridBaseY = targetPos.y;

                targetPos.y = gridBaseY;

                int tileType = mapLayout[x, z];
                if (tileType == 9)
                    targetPos.y += 0.008f;
                else if (tileType == 8)
                    targetPos.y += 0.004f;

                tilePositions[x, z] = targetPos;

                GameObject tilePrefab;
                float rotation = 12f;

                if (tileType == 1 || tileType == 6 || tileType == 7 || tileType == 9)
                {
                    GetPathPrefabAndRotation(x, z, theme, out tilePrefab, out rotation);
                }
                else if (tileType == 8)
                {
                    GetRiverPrefabAndRotation(x, z, theme, out tilePrefab, out rotation);
                }
                else
                {
                    tilePrefab = GetTilePrefab(tileType, theme);
                }

                if (tilePrefab != null)
                {
                    if (useSpawnAnimation)
                    {
                        int delay = x + z;
                        StartCoroutine(SpawnTileWithAnimation(tilePrefab, targetPos, delay, rotation, x, z, tileType));
                    }
                    else
                    {
                        InstantiateTile(tilePrefab, targetPos, rotation, x, z, tileType);
                    }
                }
            }
        }

        if (uiCanvas != null)
        {
            Debug.Log("Grid spawned - showing canvas");
            uiCanvas.gameObject.SetActive(true);
        }

        AudioManager audioManager = FindFirstObjectByType<AudioManager>();
        if (audioManager != null)
            audioManager.StartGameplayMusic();
    }

    void GetPathPrefabAndRotation(int x, int z, TileTheme theme, out GameObject prefab, out float rotation)
    {
        int currentTile = mapLayout[x, z];
        bool north = IsPath(x, z + 1);
        bool south = IsPath(x, z - 1);
        bool east = IsPath(x + 1, z);
        bool west = IsPath(x - 1, z);

        int connections = (north ? 1 : 0) + (south ? 1 : 0) + (east ? 1 : 0) + (west ? 1 : 0);
        rotation = 12f;

        if (currentTile == 6)
        {
            prefab = theme.spawnPoint;
            if (north) rotation += 180f;
            else if (south) rotation += 0f;
            else if (east) rotation += 270f;
            else if (west) rotation += 90f;
            else rotation += 0f;
            return;
        }

        if (currentTile == 7)
        {
            prefab = theme.endPoint;
            if (north) rotation += 180f;
            else if (south) rotation += 0f;
            else if (east) rotation += 270f;
            else if (west) rotation += 90f;
            else rotation += 0f;
            return;
        }

        if (currentTile == 9)
        {
            prefab = theme.bridgeTile;
            if (north && south) rotation += 90f;
            else if (east && west) rotation += 0f;
            else if (north || south) rotation += 90f;
            else if (east || west) rotation += 0f;
            else rotation += 0f;
            return;
        }

        prefab = theme.pathStraight;
        rotation = 12f;

        if (connections == 2)
        {
            if (north && south) rotation += 0f;
            else if (east && west) rotation += 90f;
            else if (north && east) { prefab = theme.pathCorner; rotation += 270f; }
            else if (east && south) { prefab = theme.pathCorner; rotation += 0f; }
            else if (south && west) { prefab = theme.pathCorner; rotation += 90f; }
            else if (west && north) { prefab = theme.pathCorner; rotation += 180f; }
        }
        else if (connections == 3 && theme.pathTJunction != null)
        {
            prefab = theme.pathTJunction;
            if (!north) rotation += 180f;
            else if (!south) rotation += 0f;
            else if (!east) rotation += 270f;
            else if (!west) rotation += 90f;
        }
        else if (connections == 3 && theme.pathTJunction == null)
        {
            // Fallback: use straight path if no T-junction available
            prefab = theme.pathStraight;
            Debug.LogWarning($"No T-Junction prefab for theme '{theme.themeName}' at ({x},{z}). Using straight path.");
        }
        else if (connections == 4 && theme.pathCross != null)
        {
            prefab = theme.pathCross;
        }
        else if (connections == 1)
        {
            prefab = theme.pathStraight;
            if (north) rotation += 0f;
            else if (south) rotation += 180f;
            else if (east) rotation += 90f;
            else if (west) rotation += 270f;
        }
    }

    void GetRiverPrefabAndRotation(int x, int z, TileTheme theme, out GameObject prefab, out float rotation)
    {
        bool north = IsRiver(x, z + 1);
        bool south = IsRiver(x, z - 1);
        bool east = IsRiver(x + 1, z);
        bool west = IsRiver(x - 1, z);

        int connections = (north ? 1 : 0) + (south ? 1 : 0) + (east ? 1 : 0) + (west ? 1 : 0);
        prefab = theme.riverStraight;
        rotation = 12f;

        if (connections == 2)
        {
            if (north && south) rotation += 0f;
            else if (east && west) rotation += 90f;
            else if (north && east) { prefab = theme.riverCorner; rotation += 270f; }
            else if (east && south) { prefab = theme.riverCorner; rotation += 0f; }
            else if (south && west) { prefab = theme.riverCorner; rotation += 90f; }
            else if (west && north) { prefab = theme.riverCorner; rotation += 180f; }
        }
        else if (connections == 1)
        {
            prefab = theme.riverStraight;
            if (north) rotation += 0f;
            else if (south) rotation += 180f;
            else if (east) rotation += 90f;
            else if (west) rotation += 270f;
        }
    }

    bool IsPath(int x, int z)
    {
        if (x < 0 || x >= gridSize || z < 0 || z >= gridSize)
            return false;
        int tile = mapLayout[x, z];
        return tile == 1 || tile == 6 || tile == 7 || tile == 9;
    }

    bool IsRiver(int x, int z)
    {
        if (x < 0 || x >= gridSize || z < 0 || z >= gridSize)
            return false;
        int tile = mapLayout[x, z];
        return tile == 8 || tile == 9;
    }

    void InstantiateTile(GameObject prefab, Vector3 position, float yRotation, int x, int z, int tileType)
    {
        position.y = gridBaseY;
        Quaternion rotation = Quaternion.Euler(0, yRotation, 0);
        GameObject tile = Instantiate(prefab, position, rotation, gridParent);
        tile.transform.localScale = Vector3.one * (tileSize * 0.95f);

        if (tile.GetComponent<Collider>() == null)
        {
            tile.AddComponent<BoxCollider>();
        }

        TileInfo info = tile.AddComponent<TileInfo>();
        info.gridX = x;
        info.gridZ = z;
    }

    IEnumerator SpawnTileWithAnimation(GameObject prefab, Vector3 targetPos, int delayIndex, float yRotation, int x, int z, int tileType)
    {
        yield return new WaitForSeconds(delayIndex * staggerDelay);
        targetPos.y = gridBaseY;
        Quaternion rotation = Quaternion.Euler(0, yRotation, 0);

        GameObject tile = Instantiate(prefab, targetPos + Vector3.up * animationHeight, rotation);
        tile.transform.localScale = Vector3.one * (tileSize * 0.95f);
        tile.transform.parent = gridParent;

        if (tile.GetComponent<Collider>() == null)
        {
            tile.AddComponent<BoxCollider>();
        }

        TileInfo info = tile.AddComponent<TileInfo>();
        info.gridX = x;
        info.gridZ = z;

        float elapsed = 0f;
        Vector3 startPos = tile.transform.position;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animationDuration;
            float easeT = Mathf.Sin(t * Mathf.PI * 0.5f);
            tile.transform.position = Vector3.Lerp(startPos, targetPos, easeT);
            yield return null;
        }

        tile.transform.position = targetPos;
    }

    GameObject GetTilePrefab(int tileType, TileTheme theme)
    {
        switch (tileType)
        {
            case 0: return theme.grassTile;
            case 2: return theme.treeTile;
            case 3: return theme.doubleTreeTile;
            case 4: return theme.quadTreeTile;
            case 5: return theme.rockTile;
            default: return theme.grassTile;
        }
    }

    public void SpawnAt(Transform target)
    {
        if (target == null) return;

        Debug.Log("SpawnAt called - about to spawn grid and show canvas");

        gridParent.position = target.position;
        gridParent.localScale = Vector3.one;
        SpawnGrid();
    }
}