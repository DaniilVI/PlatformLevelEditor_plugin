using UnityEditor;
using UnityEngine;

namespace PlatformerLevelEditor.LevelEditor
{
    public static class LevelEditorPreview
    {
        static GameObject ghostInstance;
        static LevelObjectDefinition ghostDefinitionId;

        public static void UpdateGhost(LevelObjectDefinition definition, Vector2 worldPosition, float cellSize)
        {
            if (!LevelEditorSession.ShowGhostPreview || definition == null)
            {
                DestroyGhost();
                return;
            }
            var pos = LevelEditorSession.SnapToGrid ? LevelGrid.Snap(worldPosition, cellSize) : worldPosition;
            EnsureGhost(definition);
            if (ghostInstance == null)
                return;
            ghostInstance.transform.position = new Vector3(pos.x, pos.y, 0f);
            ghostInstance.SetActive(IsInsideSceneView(pos));
        }

        public static void DestroyGhost()
        {
            if (ghostInstance == null)
                return;
            Object.DestroyImmediate(ghostInstance);
            ghostInstance = null;
            ghostDefinitionId = null;
        }

        static void EnsureGhost(LevelObjectDefinition definition)
        {
            if (definition == null)
                return;
            if (ghostInstance != null && ghostDefinitionId == definition)
                return;
            DestroyGhost();
            if (definition.Prefab == null)
                return;
            ghostInstance = (GameObject)PrefabUtility.InstantiatePrefab(definition.Prefab);
            if (ghostInstance == null)
                ghostInstance = Object.Instantiate(definition.Prefab);
            ghostInstance.name = "PLE_Ghost_" + definition.ObjectId;
            ghostInstance.hideFlags = HideFlags.HideAndDontSave;
            DisablePhysics(ghostInstance);
            ApplyGhostMaterial(ghostInstance);
            ghostDefinitionId = definition;
        }

        static void DisablePhysics(GameObject go)
        {
            var colliders = go.GetComponentsInChildren<Collider2D>(true);
            for (var i = 0; i < colliders.Length; i++)
                colliders[i].enabled = false;
            var behaviours = go.GetComponentsInChildren<MonoBehaviour>(true);
            for (var i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is PlacedLevelObject)
                    continue;
                behaviours[i].enabled = false;
            }
        }

        static void ApplyGhostMaterial(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<SpriteRenderer>(true);
            for (var i = 0; i < renderers.Length; i++)
            {
                var c = renderers[i].color;
                c.a = 0.45f;
                renderers[i].color = c;
            }
        }

        static bool IsInsideSceneView(Vector2 pos)
        {
            var sv = SceneView.lastActiveSceneView;
            if (sv == null || sv.camera == null)
                return true;
            var cam = sv.camera;
            var vp = cam.WorldToViewportPoint(new Vector3(pos.x, pos.y, 0f));
            return vp.z > 0f && vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f;
        }

        public static void DrawWirePreview(LevelObjectDefinition definition, Vector2 worldPosition, float cellSize, bool occupied)
        {
            if (definition == null)
                return;
            var pos = LevelEditorSession.SnapToGrid ? LevelGrid.Snap(worldPosition, cellSize) : worldPosition;
            var size = definition.GridSize * cellSize;
            var color = occupied ? new Color(1f, 0.2f, 0.2f, 0.9f) : new Color(0.2f, 1f, 0.4f, 0.9f);
            Handles.color = color;
            var half = size * 0.5f;
            var rect = new Vector3[]
            {
                new Vector3(pos.x - half.x, pos.y - half.y, 0f),
                new Vector3(pos.x + half.x, pos.y - half.y, 0f),
                new Vector3(pos.x + half.x, pos.y + half.y, 0f),
                new Vector3(pos.x - half.x, pos.y + half.y, 0f)
            };
            Handles.DrawAAPolyLine(3f, rect[0], rect[1], rect[2], rect[3], rect[0]);
        }

        public static void DrawLinePreview(System.Collections.Generic.List<Vector2Int> cells, float cellSize, LevelObjectDefinition definition)
        {
            if (cells == null || definition == null)
                return;
            for (var i = 0; i < cells.Count; i++)
            {
                var world = LevelGrid.FromCell(cells[i], cellSize);
                var occupied = LevelPlacementService.IsCellOccupied(cells[i]);
                DrawWirePreview(definition, world, cellSize, occupied);
            }
        }
    }
}
