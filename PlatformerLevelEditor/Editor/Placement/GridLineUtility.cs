using System.Collections.Generic;
using UnityEngine;

namespace PlatformerLevelEditor.LevelEditor
{
    public static class GridLineUtility
    {
        public static List<Vector2Int> GetLineCells(Vector2Int from, Vector2Int to)
        {
            var cells = new List<Vector2Int>();
            var x0 = from.x;
            var y0 = from.y;
            var x1 = to.x;
            var y1 = to.y;
            var dx = Mathf.Abs(x1 - x0);
            var dy = Mathf.Abs(y1 - y0);
            var sx = x0 < x1 ? 1 : -1;
            var sy = y0 < y1 ? 1 : -1;
            var err = dx - dy;
            while (true)
            {
                cells.Add(new Vector2Int(x0, y0));
                if (x0 == x1 && y0 == y1)
                    break;
                var e2 = 2 * err;
                if (e2 > -dy)
                {
                    err -= dy;
                    x0 += sx;
                }
                if (e2 < dx)
                {
                    err += dx;
                    y0 += sy;
                }
            }
            return cells;
        }

        public static List<Vector2Int> GetCellsBetween(Vector2Int from, Vector2Int to)
        {
            if (from == to)
                return new List<Vector2Int> { from };
            return GetLineCells(from, to);
        }

        public static Vector2Int ShiftLineAnchor(List<Vector2Int> line, LineAnchorMode anchor)
        {
            if (line == null || line.Count == 0)
                return Vector2Int.zero;
            if (anchor == LineAnchorMode.FirstBlock)
                return line[0];
            var mid = line.Count / 2;
            return line[mid];
        }
    }
}
