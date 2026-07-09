using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    [Header("Refs")]
    public GridRules gridRules;
    public BlockController block;
    public UIController ui;

    [Header("Levels")]
    public LevelData[] levels;
    public int currentLevelIndex = 0;

    [Header("Prefabs")]
    public GameObject solidTilePrefab;
    public GameObject goalTilePrefab;
    public GameObject breakableTilePrefab;

    [Header("Grid")]
    public float cellSize = 1f;
    public Vector3 origin = Vector3.zero;

    private Transform tilesParent;

    private void Awake()
    {
        if (tilesParent == null)
        {
            var existing = GameObject.Find("Tiles");
            if (existing != null) tilesParent = existing.transform;
            else tilesParent = new GameObject("Tiles").transform;
        }
    }

    private void Start()
    {
        if (ui != null)
        {
            ui.BindLoader(this);
            ui.SetMaxLevel(levels != null ? levels.Length : 0);
            ui.HideWinUI();
        }

        if (block != null)
        {
            block.OnWin -= HandleWin;
            block.OnWin += HandleWin;
        }

        LoadLevel(currentLevelIndex);
    }

    private void OnDestroy()
    {
        if (block != null) block.OnWin -= HandleWin;
    }

    private void HandleWin()
    {
        if (levels == null || levels.Length == 0) return;

        bool isLastLevel = currentLevelIndex >= levels.Length - 1;

        if (isLastLevel)
        {
            ui?.ShowGameFinished();
        }
        else
        {
            ui?.ShowWin();
        }
    }

    public void LoadLevel(int index)
    {
        if (levels == null || levels.Length == 0) return;

        currentLevelIndex = Mathf.Clamp(index, 0, levels.Length - 1);
        var level = levels[currentLevelIndex];
        if (level == null) return;

        level.EnsureSize();

        ui?.HideWinUI();

        // clear old tiles
        for (int i = tilesParent.childCount - 1; i >= 0; i--)
            Destroy(tilesParent.GetChild(i).gameObject);

        if (gridRules != null)
        {
            gridRules.ClearAllCellGOs();
            gridRules.SetLevel(level);
        }

        // spawn tiles
        for (int z = 0; z < level.height; z++)
        {
            for (int x = 0; x < level.width; x++)
            {
                TileType t = level.Get(x, z);
                if (t == TileType.Empty) continue;

                GameObject prefab = null;
                if (t == TileType.Solid) prefab = solidTilePrefab;
                else if (t == TileType.Goal) prefab = goalTilePrefab;
                else if (t == TileType.Breakable) prefab = breakableTilePrefab;

                if (prefab == null) continue;

                Vector3 pos = CellToWorld(x, z);
                var go = Instantiate(prefab, pos, Quaternion.identity, tilesParent);

                gridRules?.RegisterCellGO(x, z, go);
            }
        }

        // reset block
        if (block != null)
        {
            block.SetGrid(gridRules, this);
            block.ResetBlock(level.startCell);
        }

        ui?.SetLevel(currentLevelIndex + 1);
    }

    public void ResetLevel()
    {
        LoadLevel(currentLevelIndex);
    }

    public void NextLevel()
    {
        if (levels == null || levels.Length == 0) return;

        int next = currentLevelIndex + 1;

        if (next >= levels.Length)
        {
            // son leveldan sonra tekrar aynı levela dönmesin, final ekran zaten var.
            // ama butonla "NextLevel" çağrılırsa güvenlik için:
            ui?.ShowGameFinished();
            return;
        }

        LoadLevel(next);
    }

    // BlockController eski çağrıları için (uyumluluk)
    public void TryNextLevel(bool showLastLevelMessage = false)
    {
        // Bunu istersen kullanma, ama BlockController çağırıyorsa bozulmasın diye duruyor.
        NextLevel();
    }

    public void GoToMainMenu()
    {
        // Menu sahnenin adı "Menu" ise:
        SceneManager.LoadScene("Menu");
    }

    public Vector3 CellToWorld(int x, int z)
    {
        return origin + new Vector3(x * cellSize, 0f, z * cellSize);
    }

    public Vector3 CellToWorld(Vector2Int cell) => CellToWorld(cell.x, cell.y);
}





