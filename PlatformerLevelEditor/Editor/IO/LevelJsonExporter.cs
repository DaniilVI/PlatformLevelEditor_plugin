using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace PlatformerLevelEditor.LevelEditor
{
    public static class LevelJsonExporter
    {
        public static LevelData BuildFromScene(float cellSize, string levelName)
        {
            var data = LevelData.CreateEmpty(levelName, cellSize);
            var root = LevelEditorSession.LevelRoot;
            if (root == null)
                return data;
            var placed = root.GetComponentsInChildren<PlacedLevelObject>(true);
            for (var i = 0; i < placed.Length; i++)
            {
                var p = placed[i];
                var pos = p.GetSnappedPosition(cellSize);
                var rot = p.transform.eulerAngles.z;
                data.objects.Add(new LevelObjectEntry(p.DefinitionId, pos, rot, p.InstanceCustomData));
            }
            return data;
        }

        public static void ExportToFile(string path, LevelData data)
        {
            var json = JsonUtility.ToJson(data, true);
            File.WriteAllText(path, json, Encoding.UTF8);
            AssetDatabase.Refresh();
        }

        public static void ExportDialog()
        {
            var path = EditorUtility.SaveFilePanel("Export Level JSON", Application.dataPath, LevelEditorSession.LevelName, "json");
            if (string.IsNullOrEmpty(path))
                return;
            var data = BuildFromScene(LevelEditorSession.GridCellSize, LevelEditorSession.LevelName);
            ExportToFile(path, data);
            EditorUtility.DisplayDialog("Export", "Level exported successfully.", "OK");
        }
    }
}
