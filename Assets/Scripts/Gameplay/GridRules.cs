using System.Collections.Generic;
using UnityEngine;

public class GridRules : MonoBehaviour
{
    public LevelData level;

    // runtime kopya (breakable kırılınca burası değişecek)
    int[] runtimeCells;

    // cell -> spawned GameObject map
    private Dictionary<Vector2Int, GameObject> cellGOs = new Dictionary<Vector2Int, GameObject>();

    public void SetLevel(LevelData l)
    {
        level = l;
        if (level) level.EnsureSize();

        runtimeCells = (level != null) ? level.cells.ToArray() : null;
    }

    public bool InBounds(Vector2Int c) =>
        level && c.x >= 0 && c.x < level.width && c.y >= 0 && c.y < level.height;

    int Index(Vector2Int c) => c.x + c.y * level.width;

    public TileType Get(Vector2Int c)
    {
        if (!level || !InBounds(c) || runtimeCells == null) return TileType.Empty;
        return (TileType)runtimeCells[Index(c)];
    }

    public bool IsSolid(Vector2Int c) => Get(c) != TileType.Empty;
    public bool IsGoal(Vector2Int c) => Get(c) == TileType.Goal;
    public bool IsBreakable(Vector2Int c) => Get(c) == TileType.Breakable;

    // “yarısı destek varsa düşmesin” kuralı
    public bool Supports(Vector2Int a, Vector2Int b, BlockPose pose)
    {
        if (pose == BlockPose.Standing) return IsSolid(a);
        return IsSolid(a) || IsSolid(b);
    }

    // ---- Cell GameObjects ----
    public void ClearAllCellGOs()
    {
        cellGOs.Clear();
    }

    public void RegisterCellGO(int x, int z, GameObject go)
    {
        var c = new Vector2Int(x, z);
        cellGOs[c] = go;
    }

    public GameObject GetCellGO(Vector2Int c)
    {
        cellGOs.TryGetValue(c, out var go);
        return go;
    }

    public void RemoveCellGO(Vector2Int c)
    {
        if (cellGOs.ContainsKey(c))
            cellGOs.Remove(c);
    }

    // ---- Break ----
    public void Break(Vector2Int c)
    {
        if (!level || !InBounds(c) || runtimeCells == null) return;
        if (Get(c) != TileType.Breakable) return;

        runtimeCells[Index(c)] = (int)TileType.Empty;

        // Eğer tile GO hala map’te duruyorsa kaldır
        var go = GetCellGO(c);
        if (go != null) RemoveCellGO(c);
    }
}

