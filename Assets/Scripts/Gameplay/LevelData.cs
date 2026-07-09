using System.Collections.Generic;
using UnityEngine;

public enum TileType
{
    Empty = 0,
    Solid = 1,
    Goal = 2,
    Breakable = 3
}

[CreateAssetMenu(menuName = "BlockShift/Level Data", fileName = "LevelData")]
public class LevelData : ScriptableObject
{
    public int width = 10, height = 10;
    public Vector2Int startCell = new Vector2Int(1, 1);
    public List<int> cells = new List<int>();

    public void EnsureSize()
    {
        int n = width * height;
        while (cells.Count < n) cells.Add(0);
        while (cells.Count > n) cells.RemoveAt(cells.Count - 1);
    }

    public bool InBounds(int x, int z) => x >= 0 && z >= 0 && x < width && z < height;

    public int Index(int x, int z) => x + z * width;

    public TileType Get(int x, int z)
    {
        if (!InBounds(x, z)) return TileType.Empty;
        int i = Index(x, z);
        if (i < 0 || i >= cells.Count) return TileType.Empty;
        return (TileType)cells[i];
    }

    public void Set(int x, int z, TileType t)
    {
        EnsureSize();
        if (!InBounds(x, z)) return;
        int i = Index(x, z);
        if (i < 0 || i >= cells.Count) return;
        cells[i] = (int)t;
    }

    // --- Legacy compat (eski kodlar için) ---
    public TileType GetCell(int x, int z) => Get(x, z);
    public int startX => startCell.x;
    public int startY => startCell.y;
}


