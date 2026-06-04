using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace PlatformerLevelEditor.LevelEditor
{
    [InitializeOnLoad]
    public static class LevelEditorSceneController
    {
        static Vector2Int lineStartCell;
        static bool lineDragging;
        static bool paintDragging;
        static Vector2Int lastPaintCell;
        static readonly HashSet<Vector2Int> paintStrokeCells = new HashSet<Vector2Int>();

        static LevelEditorSceneController()
        {
            SceneView.duringSceneGui += OnSceneGUI;
            EditorApplication.hierarchyChanged += OnHierarchyChanged;
        }

        static void OnHierarchyChanged()
        {
            if (!LevelEditorSession.IsActive)
                return;
            LevelPlacementService.RebuildCellMap(LevelEditorSession.GridCellSize);
        }

        static void OnSceneGUI(SceneView view)
        {
            if (!LevelEditorSession.IsActive)
                return;
            if (LevelEditorSession.Catalog == null)
                return;

            LevelPlacementService.EnsureLevelRoot();
            HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));

            var e = Event.current;
            var world = GetMouseWorld(e, view);
            var cellSize = LevelEditorSession.GridCellSize;
            var def = LevelEditorSession.SelectedDefinition;

            DrawGrid(cellSize);

            if (LevelEditorSession.Mode != PlacementMode.Single)
                LevelEditorPreview.DestroyGhost();

            if (def != null)
            {
                switch (LevelEditorSession.Mode)
                {
                    case PlacementMode.Single:
                        HandleSingleMode(e, world, cellSize, def);
                        break;
                    case PlacementMode.Line:
                        HandleLineMode(e, world, cellSize, def, view);
                        break;
                    case PlacementMode.Paint:
                        HandlePaintMode(e, world, cellSize, def);
                        break;
                    case PlacementMode.Erase:
                        HandleEraseMode(e, world, cellSize);
                        break;
                }
            }

            if (e.type == EventType.Layout)
                view.Repaint();
        }

        static void HandleSingleMode(Event e, Vector2 world, float cellSize, LevelObjectDefinition def)
        {
            var snapped = LevelEditorSession.SnapToGrid ? LevelGrid.Snap(world, cellSize) : world;
            var cell = LevelGrid.ToCell(snapped, cellSize);
            var occupied = LevelPlacementService.IsCellOccupied(cell);

            if (LevelEditorSession.ShowGhostPreview)
                LevelEditorPreview.UpdateGhost(def, world, cellSize);
            else
                LevelEditorPreview.DrawWirePreview(def, world, cellSize, occupied);

            if (e.type == EventType.MouseDown && e.button == 0 && !e.alt)
            {
                if (!occupied)
                    LevelPlacementService.TryPlace(def, world, cellSize, out _);
                e.Use();
            }
            else if (e.type == EventType.MouseDown && e.button == 1)
            {
                LevelPlacementService.TryEraseAt(world, cellSize);
                LevelPlacementService.RebuildCellMap(cellSize);
                e.Use();
            }
        }

        static void HandleLineMode(Event e, Vector2 world, float cellSize, LevelObjectDefinition def, SceneView view)
        {
            var currentCell = LevelGrid.ToCell(LevelGrid.Snap(world, cellSize), cellSize);
            List<Vector2Int> previewCells = null;

            if (lineDragging)
            {
                previewCells = GridLineUtility.GetLineCells(lineStartCell, currentCell);
                if (LevelEditorSession.LineAnchor == LineAnchorMode.Center && previewCells.Count > 0)
                    previewCells = OffsetLineToAnchor(previewCells, currentCell);
            }

            if (previewCells != null)
                LevelEditorPreview.DrawLinePreview(previewCells, cellSize, def);
            else
                LevelEditorPreview.DrawWirePreview(def, world, cellSize, LevelPlacementService.IsCellOccupied(currentCell));

            if (e.type == EventType.MouseDown && e.button == 0 && !e.alt)
            {
                lineStartCell = currentCell;
                lineDragging = true;
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && e.button == 0 && lineDragging)
            {
                e.Use();
                view.Repaint();
            }
            else if (e.type == EventType.MouseUp && e.button == 0 && lineDragging)
            {
                var cells = GridLineUtility.GetLineCells(lineStartCell, currentCell);
                if (LevelEditorSession.LineAnchor == LineAnchorMode.Center)
                    cells = OffsetLineToAnchor(cells, currentCell);
                LevelPlacementService.PlaceCells(def, cells, cellSize);
                lineDragging = false;
                e.Use();
            }
        }

        static List<Vector2Int> OffsetLineToAnchor(List<Vector2Int> line, Vector2Int cursorCell)
        {
            if (line == null || line.Count == 0)
                return line;
            var anchor = GridLineUtility.ShiftLineAnchor(line, LineAnchorMode.Center);
            var offset = cursorCell - anchor;
            var shifted = new List<Vector2Int>(line.Count);
            for (var i = 0; i < line.Count; i++)
                shifted.Add(line[i] + offset);
            return shifted;
        }

        static void HandlePaintMode(Event e, Vector2 world, float cellSize, LevelObjectDefinition def)
        {
            var cell = LevelGrid.ToCell(LevelGrid.Snap(world, cellSize), cellSize);

            if (!paintDragging)
                LevelEditorPreview.DrawWirePreview(def, world, cellSize, LevelPlacementService.IsCellOccupied(cell));

            if (e.type == EventType.MouseDown && e.button == 0 && !e.alt)
            {
                paintDragging = true;
                paintStrokeCells.Clear();
                lastPaintCell = cell;
                TryPaintCell(def, cell, cellSize);
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && e.button == 0 && paintDragging)
            {
                var stroke = GridLineUtility.GetCellsBetween(lastPaintCell, cell);
                for (var i = 0; i < stroke.Count; i++)
                    TryPaintCell(def, stroke[i], cellSize);
                lastPaintCell = cell;
                e.Use();
            }
            else if (e.type == EventType.MouseUp && e.button == 0 && paintDragging)
            {
                paintDragging = false;
                paintStrokeCells.Clear();
                e.Use();
            }
        }

        static void TryPaintCell(LevelObjectDefinition def, Vector2Int cell, float cellSize)
        {
            if (paintStrokeCells.Contains(cell))
                return;
            if (LevelPlacementService.IsCellOccupied(cell))
                return;
            paintStrokeCells.Add(cell);
            var world = LevelGrid.FromCell(cell, cellSize);
            LevelPlacementService.TryPlace(def, world, cellSize, out _);
        }

        static void HandleEraseMode(Event e, Vector2 world, float cellSize)
        {
            if (e.type == EventType.MouseDown && e.button == 0 && !e.alt)
            {
                paintDragging = true;
                LevelPlacementService.TryEraseAt(world, cellSize);
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && e.button == 0 && paintDragging)
            {
                LevelPlacementService.TryEraseAt(world, cellSize);
                e.Use();
            }
            else if (e.type == EventType.MouseUp && e.button == 0)
            {
                paintDragging = false;
                LevelPlacementService.RebuildCellMap(cellSize);
                e.Use();
            }
        }

        static Vector2 GetMouseWorld(Event e, SceneView view)
        {
            var ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            var plane = new Plane(Vector3.forward, Vector3.zero);
            if (!plane.Raycast(ray, out var dist))
                return Vector2.zero;
            var p = ray.GetPoint(dist);
            return new Vector2(p.x, p.y);
        }

        static void DrawGrid(float cellSize)
        {
            if (cellSize <= 0.0001f)
                return;
            var sv = SceneView.lastActiveSceneView;
            if (sv == null || sv.camera == null)
                return;
            var cam = sv.camera;
            var corners = GetCameraWorldBounds(cam);
            Handles.color = new Color(1f, 1f, 1f, 0.08f);
            var minX = Mathf.Floor(corners.min.x / cellSize) * cellSize;
            var maxX = Mathf.Ceil(corners.max.x / cellSize) * cellSize;
            var minY = Mathf.Floor(corners.min.y / cellSize) * cellSize;
            var maxY = Mathf.Ceil(corners.max.y / cellSize) * cellSize;
            for (var x = minX; x <= maxX; x += cellSize)
                Handles.DrawLine(new Vector3(x, minY, 0f), new Vector3(x, maxY, 0f));
            for (var y = minY; y <= maxY; y += cellSize)
                Handles.DrawLine(new Vector3(minX, y, 0f), new Vector3(maxX, y, 0f));
        }

        static Rect GetCameraWorldBounds(Camera cam)
        {
            var bl = cam.ViewportToWorldPoint(new Vector3(0f, 0f, Mathf.Abs(cam.transform.position.z)));
            var tr = cam.ViewportToWorldPoint(new Vector3(1f, 1f, Mathf.Abs(cam.transform.position.z)));
            return Rect.MinMaxRect(
                Mathf.Min(bl.x, tr.x),
                Mathf.Min(bl.y, tr.y),
                Mathf.Max(bl.x, tr.x),
                Mathf.Max(bl.y, tr.y));
        }

        public static void OnEditorDeactivated()
        {
            lineDragging = false;
            paintDragging = false;
            paintStrokeCells.Clear();
            LevelEditorPreview.DestroyGhost();
        }
    }
}
