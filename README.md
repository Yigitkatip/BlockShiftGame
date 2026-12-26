# Blockshift

A 3D puzzle game made with Unity and C#. Roll a two-cell block across a grid and stand it upright on the goal tile without falling off.

## How to play

| Key | Action |
| --- | --- |
| W / A / S / D | Roll the block |
| R | Restart the level |
| N | Skip to the next level |

- The block can stand upright on one cell or lie flat across two.
- A standing block needs a tile under it. A lying block needs a tile under at least one half. Otherwise it falls and the level restarts.
- There are 7 levels.
- Breakable tiles collapse when the block stands upright on them.

## How it works

- **Levels** are `ScriptableObject` assets (`LevelData`) with a custom Unity editor, so new levels need no code.
- **`LevelLoader`** builds the tiles for each level and handles progress between levels.
- **`BlockController`** calculates the next position of the block and animates the roll.
- **`GridRules`** checks for support, goal and breakable tiles.
- **`UIController`** updates the level display and the win screen.

## Run it

1. Clone the repository.
2. Open the folder in Unity Hub with Unity **6000.1.10f1**.
3. Open `Assets/Menu.unity` and press Play.
