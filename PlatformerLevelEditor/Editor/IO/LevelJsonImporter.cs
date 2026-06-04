using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace PlatformerLevelEditor.LevelEditor
{
    public static class LevelJsonImporter
    {
        public static LevelData LoadFromFile(string path)
        {
            if (!File.Exists(path))
                return null;
            var json = File.ReadAllText(path, Encoding.UTF8);
            return JsonUtility.FromJson<LevelData>(json);
        }

        public static void ImportToScene(LevelData data)
        {
            if (data == null || LevelEditorSession.Catalog == null)
                return;
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Import Level");
            LevelPlacementService.ClearLevel();
            LevelEditorSession.GridCellSize = data.gridCellSize > 0.0001f ? data.gridCellSize : LevelEditorSession.GridCellSize;
            LevelEditorSession.LevelName = data.levelName;
            for (var i = 0; i < data.objects.Count; i++)
            {
                var entry = data.objects[i];
                if (!LevelEditorSession.Catalog.TryGetDefinition(entry.definitionId, out var def))
                    continue;
                LevelPlacementService.TryPlace(def, entry.position, data.gridCellSize, out var placed);
                if (placed != null)
                {
                    placed.Initialize(entry.definitionId, entry.customDataJson);
                    placed.transform.rotation = Quaternion.Euler(0f, 0f, entry.rotationZ);
                }
            }
            LevelPlacementService.RebuildCellMap(data.gridCellSize);
            Undo.CollapseUndoOperations(group);
            SceneView.RepaintAll();
        }

        public static void ImportDialog()
        {
            var path = EditorUtility.OpenFilePanel("Import Level JSON", Application.dataPath, "json");
            if (string.IsNullOrEmpty(path))
                return;
            var data = LoadFromFile(path);
            if (data == null)
            {
                EditorUtility.DisplayDialog("Import", "Failed to parse level file.", "OK");
                return;
            }
            ImportToScene(data);
            EditorUtility.DisplayDialog("Import", "Level imported successfully.", "OK");
        }
    }
}
