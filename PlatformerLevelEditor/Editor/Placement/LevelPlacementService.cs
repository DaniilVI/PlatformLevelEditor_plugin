using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace PlatformerLevelEditor.LevelEditor
{
    public static class LevelPlacementService
    {
        static readonly Dictionary<Vector2Int, PlacedLevelObject> CellMap = new Dictionary<Vector2Int, PlacedLevelObject>();

        public static void RebuildCellMap(float cellSize)
        {
            CellMap.Clear();
            var root = LevelEditorSession.LevelRoot;
            if (root == null)
                return;
            var placed = root.GetComponentsInChildren<PlacedLevelObject>(true);
            for (var i = 0; i < placed.Length; i++)
                RegisterObject(placed[i], cellSize);
        }

        public static void RegisterObject(PlacedLevelObject obj, float cellSize)
        {
            if (obj == null)
                return;
            var cell = LevelGrid.ToCell(obj.transform.position, cellSize);
            CellMap[cell] = obj;
        }

        public static bool IsCellOccupied(Vector2Int cell)
        {
            return CellMap.ContainsKey(cell);
        }

        public static bool TryPlace(LevelObjectDefinition definition, Vector2 worldPosition, float cellSize, out PlacedLevelObject placed)
        {
            placed = null;
            if (definition == null || definition.Prefab == null)
                return false;
            var pos = LevelEditorSession.SnapToGrid ? LevelGrid.Snap(worldPosition, cellSize) : worldPosition;
            var cell = LevelGrid.ToCell(pos, cellSize);
            if (IsCellOccupied(cell))
                return false;
            var root = EnsureLevelRoot();
            var go = (GameObject)PrefabUtility.InstantiatePrefab(definition.Prefab, root);
            if (go == null)
                go = Object.Instantiate(definition.Prefab, root);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            placed = go.GetComponent<PlacedLevelObject>();
            if (placed == null)
                placed = go.AddComponent<PlacedLevelObject>();
            placed.Initialize(definition.ObjectId, string.Empty);
            Undo.RegisterCreatedObjectUndo(go, "Place Level Object");
            CellMap[cell] = placed;
            EditorUtility.SetDirty(root.gameObject);
            return true;
        }

        public static bool TryEraseAt(Vector2 worldPosition, float cellSize)
        {
            var pos = LevelEditorSession.SnapToGrid ? LevelGrid.Snap(worldPosition, cellSize) : worldPosition;
            var cell = LevelGrid.ToCell(pos, cellSize);
            if (!CellMap.TryGetValue(cell, out var obj) || obj == null)
                return false;
            CellMap.Remove(cell);
            Undo.DestroyObjectImmediate(obj.gameObject);
            return true;
        }

        public static int PlaceCells(LevelObjectDefinition definition, IEnumerable<Vector2Int> cells, float cellSize)
        {
            var count = 0;
            foreach (var cell in cells)
            {
                if (IsCellOccupied(cell))
                    continue;
                var world = LevelGrid.FromCell(cell, cellSize);
                if (TryPlace(definition, world, cellSize, out _))
                    count++;
            }
            return count;
        }

        public static Transform EnsureLevelRoot()
        {
            if (LevelEditorSession.LevelRoot != null)
                return LevelEditorSession.LevelRoot;
            var existing = GameObject.Find(LevelEditorPaths.LevelRootName);
            if (existing != null)
            {
                LevelEditorSession.LevelRoot = existing.transform;
                return LevelEditorSession.LevelRoot;
            }
            var rootGo = new GameObject(LevelEditorPaths.LevelRootName);
            Undo.RegisterCreatedObjectUndo(rootGo, "Create Level Root");
            LevelEditorSession.LevelRoot = rootGo.transform;
            return LevelEditorSession.LevelRoot;
        }

        public static void ClearLevel()
        {
            var root = LevelEditorSession.LevelRoot;
            if (root == null)
                return;
            var children = new List<GameObject>();
            for (var i = 0; i < root.childCount; i++)
                children.Add(root.GetChild(i).gameObject);
            for (var i = children.Count - 1; i >= 0; i--)
                Undo.DestroyObjectImmediate(children[i]);
            CellMap.Clear();
        }
    }
}
