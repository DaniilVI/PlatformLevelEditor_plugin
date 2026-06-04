using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using PlatformerLevelEditor.Gameplay;

namespace PlatformerLevelEditor.LevelEditor
{
    public static class DefaultAssetsGenerator
    {
        struct BuiltinSpec
        {
            public string id;
            public string displayName;
            public LevelObjectType type;
            public Color color;
            public Vector2 size;
            public bool trigger;
            public System.Type behaviour;
        }

        static readonly BuiltinSpec[] Builtins =
        {
            new BuiltinSpec { id = "block_solid", displayName = "Solid Block", type = LevelObjectType.SolidBlock, color = new Color(0.45f, 0.55f, 0.7f), size = Vector2.one, behaviour = typeof(PlatformSolid) },
            new BuiltinSpec { id = "spike", displayName = "Spike", type = LevelObjectType.Spike, color = new Color(0.85f, 0.25f, 0.25f), size = Vector2.one, trigger = true, behaviour = typeof(SpikeHazard) },
            new BuiltinSpec { id = "button", displayName = "Pressure Button", type = LevelObjectType.PressureButton, color = new Color(0.3f, 0.8f, 0.35f), size = Vector2.one, trigger = true, behaviour = typeof(PressureButton) },
            new BuiltinSpec { id = "gate", displayName = "Gate", type = LevelObjectType.Gate, color = new Color(0.65f, 0.45f, 0.2f), size = Vector2.one, behaviour = typeof(Gate) },
            new BuiltinSpec { id = "key", displayName = "Key", type = LevelObjectType.Key, color = new Color(0.95f, 0.85f, 0.2f), size = Vector2.one, trigger = true, behaviour = typeof(KeyPickup) },
            new BuiltinSpec { id = "moving_platform", displayName = "Moving Platform", type = LevelObjectType.MovingPlatform, color = new Color(0.5f, 0.75f, 0.9f), size = new Vector2(2f, 0.5f), behaviour = typeof(MovingPlatform) },
            new BuiltinSpec { id = "spawn_player", displayName = "Player Spawn", type = LevelObjectType.SpawnPoint, color = new Color(0.3f, 0.9f, 0.95f), size = Vector2.one, trigger = true, behaviour = typeof(SpawnPoint) },
            new BuiltinSpec { id = "goal", displayName = "Goal", type = LevelObjectType.Goal, color = new Color(0.95f, 0.5f, 0.95f), size = Vector2.one, trigger = true, behaviour = typeof(LevelGoal) }
        };

        [MenuItem("Tools/Platformer Level Editor/Setup Default Assets")]
        public static void GenerateAll()
        {
            EnsureFolders();
            var sprite = GetBuiltinSprite();
            var definitions = new List<LevelObjectDefinition>();

            for (var i = 0; i < Builtins.Length; i++)
            {
                var spec = Builtins[i];
                var prefabPath = LevelEditorPaths.Prefabs + "/" + spec.id + ".prefab";
                var defPath = LevelEditorPaths.Definitions + "/" + spec.id + ".asset";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab == null)
                    prefab = CreatePrefab(spec, sprite, prefabPath);
                var def = AssetDatabase.LoadAssetAtPath<LevelObjectDefinition>(defPath);
                if (def == null)
                {
                    def = ScriptableObject.CreateInstance<LevelObjectDefinition>();
                    def.SetIdentity(spec.id, spec.displayName, spec.type);
                    def.SetPrefab(prefab);
                    def.SetGridSize(GetGridSize(spec));
                    AssetDatabase.CreateAsset(def, defPath);
                }
                else
                {
                    def.SetIdentity(spec.id, spec.displayName, spec.type);
                    def.SetPrefab(prefab);
                    def.SetGridSize(GetGridSize(spec));
                    EditorUtility.SetDirty(def);
                }
                definitions.Add(def);
            }

            var catalog = AssetDatabase.LoadAssetAtPath<LevelObjectCatalog>(LevelEditorPaths.CatalogAsset);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<LevelObjectCatalog>();
                AssetDatabase.CreateAsset(catalog, LevelEditorPaths.CatalogAsset);
            }
            catalog.SetDefinitions(definitions);
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            LevelEditorSession.Catalog = catalog;
            EditorUtility.DisplayDialog("Setup", "Default catalog, prefabs and definitions created.", "OK");
        }

        static void EnsureFolders()
        {
            CreateFolderChain("Assets/PlatformerLevelEditor/Generated");
            CreateFolderChain(LevelEditorPaths.Prefabs);
            CreateFolderChain(LevelEditorPaths.Definitions);
        }

        static void CreateFolderChain(string target)
        {
            var parts = target.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        static GameObject CreatePrefab(BuiltinSpec spec, Sprite sprite, string path)
        {
            var go = new GameObject(spec.displayName);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = spec.color;
            sr.sortingOrder = 0;
            var scale = spec.size;
            go.transform.localScale = new Vector3(scale.x, scale.y, 1f);

            if (spec.trigger)
            {
                var box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
            }
            else
            {
                go.AddComponent<BoxCollider2D>();
            }

            if (spec.behaviour != null)
                go.AddComponent(spec.behaviour);

            go.AddComponent<PlacedLevelObject>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        static Vector2 GetGridSize(BuiltinSpec spec)
        {
            if (spec.id == "moving_platform")
                return new Vector2(2f, 1f);
            return Vector2.one;
        }

        static Sprite GetBuiltinSprite()
        {
            var tex = AssetDatabase.GetBuiltinExtraResource<Texture2D>("UI/Skin/UISprite.psd");
            if (tex == null)
                tex = Texture2D.whiteTexture;
            return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
        }
    }
}
