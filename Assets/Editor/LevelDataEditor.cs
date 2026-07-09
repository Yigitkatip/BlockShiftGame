using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LevelData))]
public class LevelDataEditor : Editor
{
    private const int CELL_EMPTY = 0;
    private const int CELL_SOLID = 1;
    private const int CELL_GOAL  = 2;
    private const int CELL_BREAKABLE = 3;


    public override void OnInspectorGUI()
    {
        var level = (LevelData)target;
        if (level == null) return;

        // Default fields (width/height/startCell/cells)
        DrawDefaultInspector();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Level Painter", EditorStyles.boldLabel);

        // Ensure list size matches width*height
        if (GUILayout.Button("Ensure Cells Size (width*height)"))
        {
            Undo.RecordObject(level, "Ensure Cells Size");
            level.EnsureSize();
            EditorUtility.SetDirty(level);
        }

        if (level.width <= 0 || level.height <= 0)
        {
            EditorGUILayout.HelpBox("Width/Height must be > 0", MessageType.Warning);
            return;
        }

        level.EnsureSize();

        EditorGUILayout.Space(6);

        EditorGUILayout.LabelField("Paint Mode:");
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Paint Solid (1)")) _paintValue = CELL_SOLID;
        if (GUILayout.Button("Paint Empty (0)")) _paintValue = CELL_EMPTY;
        if (GUILayout.Button("Paint Goal (2)"))  _paintValue = CELL_GOAL;
        EditorGUILayout.EndHorizontal();
        if (GUILayout.Button("Paint Breakable (3)")) _paintValue = CELL_BREAKABLE;


        EditorGUILayout.Space(4);

        _setStartMode = GUILayout.Toggle(_setStartMode, "Set Start Cell Mode (click a cell)");

        EditorGUILayout.Space(8);

        DrawGrid(level);

        EditorGUILayout.Space(8);
        EditorGUILayout.HelpBox(
            "Left click: paint selected type (or set start cell if Start Mode is on).\n" +
            "Goal should be placed on a solid platform cell.",
            MessageType.Info
        );

        if (GUI.changed)
        {
            EditorUtility.SetDirty(level);
        }
    }

    private int _paintValue = CELL_SOLID;
    private bool _setStartMode = false;

    private void DrawGrid(LevelData level)
    {
        // Simple grid of buttons
        // We draw Z from top to bottom so it looks like a map.
        for (int z = level.height - 1; z >= 0; z--)
        {
            EditorGUILayout.BeginHorizontal();
            for (int x = 0; x < level.width; x++)
            {
                int idx = x + z * level.width;
                int v = (idx >= 0 && idx < level.cells.Count) ? level.cells[idx] : 0;

                var cellRect = GUILayoutUtility.GetRect(22, 22, GUILayout.ExpandWidth(false));
                var label = GetCellLabel(v, level.startCell, x, z);

                var oldColor = GUI.backgroundColor;
                GUI.backgroundColor = GetCellColor(v, level.startCell, x, z);

                if (GUI.Button(cellRect, label))
                {
                    Undo.RecordObject(level, "Paint Cell");

                    if (_setStartMode)
                    {
                        level.startCell = new Vector2Int(x, z);
                    }
                    else
                    {
                        // If painting Goal, clear old goals (optional but handy)
                        if (_paintValue == CELL_GOAL)
                        {
                            for (int i = 0; i < level.cells.Count; i++)
                                if (level.cells[i] == CELL_GOAL) level.cells[i] = CELL_SOLID;
                        }

                        level.cells[idx] = _paintValue;
                    }

                    EditorUtility.SetDirty(level);
                }

                GUI.backgroundColor = oldColor;
            }
            EditorGUILayout.EndHorizontal();
        }
    }

    private string GetCellLabel(int v, Vector2Int start, int x, int z)
    {
        bool isStart = (start.x == x && start.y == z);
        if (isStart) return "S";
return v switch
{
    CELL_EMPTY => ".",
    CELL_SOLID => "#",
    CELL_GOAL  => "G",
    CELL_BREAKABLE => "B",
    _ => "?"
};

    }

    private Color GetCellColor(int v, Vector2Int start, int x, int z)
    {
        bool isStart = (start.x == x && start.y == z);
        if (isStart) return new Color(0.4f, 0.8f, 1f);

        return v switch
        {
            CELL_EMPTY => new Color(0.2f, 0.2f, 0.2f),
            CELL_SOLID => new Color(0.7f, 0.7f, 0.7f),
            CELL_GOAL  => new Color(0.4f, 1f, 0.4f),
            CELL_BREAKABLE => new Color(1f, 0.6f, 0.2f), // turuncu
            _ => Color.magenta
        };
    }
}