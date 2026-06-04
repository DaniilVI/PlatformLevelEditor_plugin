using UnityEngine;

namespace PlatformerLevelEditor
{
    public static class LevelGrid
    {
        public static Vector2 Snap(Vector2 world, float cellSize)
        {
            if (cellSize <= 0.0001f)
                return world;
            return new Vector2(
                Mathf.Round(world.x / cellSize) * cellSize,
                Mathf.Round(world.y / cellSize) * cellSize);
        }

        public static Vector2Int ToCell(Vector2 world, float cellSize)
        {
            if (cellSize <= 0.0001f)
                return Vector2Int.zero;
            return new Vector2Int(
                Mathf.RoundToInt(world.x / cellSize),
                Mathf.RoundToInt(world.y / cellSize));
        }

        public static Vector2 FromCell(Vector2Int cell, float cellSize)
        {
            return new Vector2(cell.x * cellSize, cell.y * cellSize);
        }
    }
}
