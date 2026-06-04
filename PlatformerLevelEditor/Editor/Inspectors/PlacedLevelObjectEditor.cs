using UnityEditor;
using UnityEngine;

namespace PlatformerLevelEditor.LevelEditor
{
    [CustomEditor(typeof(PlacedLevelObject))]
    public class PlacedLevelObjectEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject, "m_Script");
            serializedObject.ApplyModifiedProperties();

            var placed = (PlacedLevelObject)target;
            EditorGUILayout.LabelField("Definition Id", placed.DefinitionId);
            if (GUILayout.Button("Erase From Level"))
            {
                var cellSize = LevelEditorSession.GridCellSize > 0.0001f ? LevelEditorSession.GridCellSize : 1f;
                Undo.DestroyObjectImmediate(placed.gameObject);
                LevelPlacementService.RebuildCellMap(cellSize);
            }
        }
    }
}
