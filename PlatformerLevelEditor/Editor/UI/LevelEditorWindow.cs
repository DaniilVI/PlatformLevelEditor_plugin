using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace PlatformerLevelEditor.LevelEditor
{
    public class LevelEditorWindow : EditorWindow
    {
        Vector2 paletteScroll;
        Vector2 definitionScroll;
        string newObjectId = "custom_object";
        string newObjectName = "Custom Object";
        LevelObjectDefinition editingDefinition;
        UnityEditor.Editor definitionInspector;

        [MenuItem("Tools/Platformer Level Editor")]
        public static void Open()
        {
            var window = GetWindow<LevelEditorWindow>("Platformer Editor");
            window.minSize = new Vector2(360f, 480f);
            window.Show();
        }

        void OnEnable()
        {
            LevelEditorSession.IsActive = true;
            TryLoadDefaultCatalog();
            LevelPlacementService.RebuildCellMap(LevelEditorSession.GridCellSize);
        }

        void OnDisable()
        {
            LevelEditorSession.IsActive = false;
            LevelEditorSceneController.OnEditorDeactivated();
            definitionInspector = null;
        }

        void OnGUI()
        {
            DrawHeader();
            DrawSessionSettings();
            EditorGUILayout.Space(6f);
            DrawPlacementTools();
            EditorGUILayout.Space(6f);
            DrawPalette();
            EditorGUILayout.Space(6f);
            DrawDefinitionTools();
            EditorGUILayout.Space(6f);
            DrawImportExport();
        }

        void DrawHeader()
        {
            EditorGUILayout.LabelField("Platformer Level Editor", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Setup Default Assets", GUILayout.Height(24f)))
                    DefaultAssetsGenerator.GenerateAll();
                if (GUILayout.Button("Rebuild Grid Map"))
                    LevelPlacementService.RebuildCellMap(LevelEditorSession.GridCellSize);
            }
        }

        void DrawSessionSettings()
        {
            EditorGUILayout.LabelField("Level", EditorStyles.boldLabel);
            LevelEditorSession.LevelName = EditorGUILayout.TextField("Name", LevelEditorSession.LevelName);
            LevelEditorSession.GridCellSize = EditorGUILayout.FloatField("Grid Cell Size", LevelEditorSession.GridCellSize);
            LevelEditorSession.SnapToGrid = EditorGUILayout.Toggle("Snap To Grid", LevelEditorSession.SnapToGrid);
            LevelEditorSession.ShowGhostPreview = EditorGUILayout.Toggle("Ghost Preview", LevelEditorSession.ShowGhostPreview);

            var catalog = (LevelObjectCatalog)EditorGUILayout.ObjectField("Catalog", LevelEditorSession.Catalog, typeof(LevelObjectCatalog), false);
            if (catalog != LevelEditorSession.Catalog)
            {
                LevelEditorSession.Catalog = catalog;
                LevelEditorSession.SelectedDefinition = null;
            }

            var root = (Transform)EditorGUILayout.ObjectField("Level Root", LevelEditorSession.LevelRoot, typeof(Transform), true);
            if (root != LevelEditorSession.LevelRoot)
                LevelEditorSession.LevelRoot = root;

            if (GUILayout.Button("Find Or Create Level Root"))
                LevelPlacementService.EnsureLevelRoot();
        }

        void DrawPlacementTools()
        {
            EditorGUILayout.LabelField("Placement", EditorStyles.boldLabel);
            LevelEditorSession.Mode = (PlacementMode)GUILayout.Toolbar((int)LevelEditorSession.Mode, new[] { "Single", "Line", "Paint", "Erase" });
            if (LevelEditorSession.Mode == PlacementMode.Line)
                LevelEditorSession.LineAnchor = (LineAnchorMode)EditorGUILayout.EnumPopup("Line Anchor", LevelEditorSession.LineAnchor);

            var selected = LevelEditorSession.SelectedDefinition;
            EditorGUILayout.LabelField("Selected", selected != null ? selected.DisplayName + " (" + selected.ObjectId + ")" : "None");
        }

        void DrawPalette()
        {
            EditorGUILayout.LabelField("Object Palette", EditorStyles.boldLabel);
            if (LevelEditorSession.Catalog == null)
            {
                EditorGUILayout.HelpBox("Assign a catalog or run Setup Default Assets.", MessageType.Info);
                return;
            }

            paletteScroll = EditorGUILayout.BeginScrollView(paletteScroll, GUILayout.MinHeight(140f));
            var defs = LevelEditorSession.Catalog.Definitions;
            for (var i = 0; i < defs.Count; i++)
            {
                var def = defs[i];
                if (def == null)
                    continue;
                using (new EditorGUILayout.HorizontalScope())
                {
                    var isSelected = LevelEditorSession.SelectedDefinition == def;
                    var style = isSelected ? EditorStyles.helpBox : EditorStyles.label;
                    if (GUILayout.Button(def.DisplayName, style, GUILayout.Height(22f)))
                    {
                        LevelEditorSession.SelectedDefinition = def;
                        LevelEditorPreview.DestroyGhost();
                        Repaint();
                        SceneView.RepaintAll();
                    }
                    if (GUILayout.Button("Edit", GUILayout.Width(44f)))
                    {
                        editingDefinition = def;
                        definitionInspector = null;
                        Selection.activeObject = def;
                    }
                }
            }
            EditorGUILayout.EndScrollView();
        }

        void DrawDefinitionTools()
        {
            EditorGUILayout.LabelField("Definitions", EditorStyles.boldLabel);
            newObjectId = EditorGUILayout.TextField("New Id", newObjectId);
            newObjectName = EditorGUILayout.TextField("New Name", newObjectName);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Create Custom"))
                    CreateCustomDefinition();
                if (GUILayout.Button("Duplicate Selected"))
                    DuplicateSelectedDefinition();
            }

            editingDefinition = (LevelObjectDefinition)EditorGUILayout.ObjectField("Edit Asset", editingDefinition, typeof(LevelObjectDefinition), false);
            if (editingDefinition != null)
            {
                if (definitionInspector == null || definitionInspector.target != editingDefinition)
                    definitionInspector = Editor.CreateEditor(editingDefinition);
                definitionScroll = EditorGUILayout.BeginScrollView(definitionScroll, GUILayout.MaxHeight(180f));
                definitionInspector.OnInspectorGUI();
                EditorGUILayout.EndScrollView();
                if (GUILayout.Button("Add To Catalog"))
                    AddDefinitionToCatalog(editingDefinition);
            }
        }

        void DrawImportExport()
        {
            EditorGUILayout.LabelField("IO", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Export JSON"))
                    LevelJsonExporter.ExportDialog();
                if (GUILayout.Button("Import JSON"))
                    LevelJsonImporter.ImportDialog();
            }
            if (GUILayout.Button("Clear Level"))
            {
                if (EditorUtility.DisplayDialog("Clear Level", "Remove all placed objects?", "Clear", "Cancel"))
                    LevelPlacementService.ClearLevel();
            }
        }

        void CreateCustomDefinition()
        {
            if (LevelEditorSession.Catalog == null)
                return;
            if (string.IsNullOrWhiteSpace(newObjectId))
                return;
            var path = LevelEditorPaths.Definitions + "/" + newObjectId + ".asset";
            EnsureFolder(LevelEditorPaths.Definitions);
            if (AssetDatabase.LoadAssetAtPath<LevelObjectDefinition>(path) != null)
            {
                EditorUtility.DisplayDialog("Create", "Definition with this id already exists.", "OK");
                return;
            }
            var def = ScriptableObject.CreateInstance<LevelObjectDefinition>();
            def.SetIdentity(newObjectId, newObjectName, LevelObjectType.Custom);
            def.SetGridSize(Vector2.one);
            AssetDatabase.CreateAsset(def, path);
            AssetDatabase.SaveAssets();
            LevelEditorSession.Catalog.AddDefinition(def);
            EditorUtility.SetDirty(LevelEditorSession.Catalog);
            LevelEditorSession.SelectedDefinition = def;
            editingDefinition = def;
            definitionInspector = null;
        }

        void DuplicateSelectedDefinition()
        {
            var source = LevelEditorSession.SelectedDefinition;
            if (source == null || LevelEditorSession.Catalog == null)
                return;
            var newId = source.ObjectId + "_copy";
            var path = AssetDatabase.GenerateUniqueAssetPath(LevelEditorPaths.Definitions + "/" + newId + ".asset");
            EnsureFolder(LevelEditorPaths.Definitions);
            var copy = source.DuplicateAsNew(newId, source.DisplayName + " Copy");
            AssetDatabase.CreateAsset(copy, path);
            AssetDatabase.SaveAssets();
            LevelEditorSession.Catalog.AddDefinition(copy);
            EditorUtility.SetDirty(LevelEditorSession.Catalog);
            LevelEditorSession.SelectedDefinition = copy;
            editingDefinition = copy;
            definitionInspector = null;
        }

        void AddDefinitionToCatalog(LevelObjectDefinition def)
        {
            if (LevelEditorSession.Catalog == null || def == null)
                return;
            LevelEditorSession.Catalog.AddDefinition(def);
            EditorUtility.SetDirty(LevelEditorSession.Catalog);
        }

        void TryLoadDefaultCatalog()
        {
            if (LevelEditorSession.Catalog != null)
                return;
            var catalog = AssetDatabase.LoadAssetAtPath<LevelObjectCatalog>(LevelEditorPaths.CatalogAsset);
            if (catalog != null)
                LevelEditorSession.Catalog = catalog;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;
            var parts = path.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
