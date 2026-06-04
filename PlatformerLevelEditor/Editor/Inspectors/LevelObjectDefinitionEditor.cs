using UnityEditor;
using UnityEngine;

namespace PlatformerLevelEditor.LevelEditor
{
    [CustomEditor(typeof(LevelObjectDefinition))]
    public class LevelObjectDefinitionEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject, "m_Script");
            serializedObject.ApplyModifiedProperties();

            var def = (LevelObjectDefinition)target;
            EditorGUILayout.Space(8f);
            if (GUILayout.Button("Select In Level Editor"))
            {
                LevelEditorSession.SelectedDefinition = def;
                LevelEditorWindow.Open();
            }
            if (def.Prefab != null && GUILayout.Button("Ping Prefab"))
                EditorGUIUtility.PingObject(def.Prefab);
        }
    }
}
