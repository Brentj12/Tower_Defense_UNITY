using UnityEngine;

[CreateAssetMenu(fileName = "MapLayout", menuName = "Map Layouts")]
public class MapLayout : ScriptableObject
{
    [Header("Map Info")]
    public string mapName = "Map 1";
    public int mapNumber = 1;

    [Header("Theme")]
    [Tooltip("Which theme index to use for this map (0 = first theme, 1 = second, etc.)")]
    public int themeIndex = 0;

    [Header("Map Data")]
    [Tooltip("Paste your map here as comma-separated values. Each row on a new line.")]
    [TextArea(15, 20)]
    // 0 = Grass (empty ground)
    // 1 = Path (where enemies walk)
    // 2 = Single Tree
    // 3 = Double Tree
    // 4 = Quad Tree (cluster of 4)
    // 5 = Rock
    // 6 = Spawn Point (where enemies appear) - NEED EXACTLY ONE
    // 7 = End Point (your castle) - NEED EXACTLY ONE
    // 8 = River
    // 9 = Bridge (path over river)
    public string mapData =
@"0,0,2,2,0,8,0,0,0,2,0,3,4,4,4
6,1,1,1,1,9,1,1,1,0,3,3,3,4,4
0,0,0,0,0,8,0,0,1,0,2,0,3,3,4
4,3,0,0,0,8,0,0,1,0,5,0,2,3,3
4,0,0,0,0,8,8,8,1,0,0,0,3,3,0
0,5,0,0,0,0,0,8,1,0,0,0,2,5,0
0,1,1,1,1,1,0,8,1,0,4,0,5,0,2
0,1,0,0,0,1,0,8,1,1,1,1,0,0,0
2,1,0,0,0,1,2,8,0,0,0,1,0,0,0
2,1,1,1,1,1,1,9,1,1,1,1,0,2,0
0,2,0,0,0,1,0,8,0,0,0,0,0,5,0
0,0,0,0,3,1,0,8,0,0,5,0,0,0,0
0,5,0,0,0,1,1,9,1,1,1,1,1,2,0
5,2,5,0,0,0,0,8,0,0,0,0,1,0,0
2,3,5,5,0,0,0,8,2,0,0,0,7,0,0";

    public int gridSize = 15;

    public int[,] GetMapLayout()
    {
        int[,] layout = new int[gridSize, gridSize];
        string[] rows = mapData.Split('\n');
        for (int x = 0; x < gridSize && x < rows.Length; x++)
        {
            string[] values = rows[x].Trim().Split(',');
            for (int z = 0; z < gridSize && z < values.Length; z++)
            {
                if (int.TryParse(values[z].Trim(), out int tileType))
                {
                    layout[x, z] = tileType;
                }
            }
        }
        return layout;
    }
}