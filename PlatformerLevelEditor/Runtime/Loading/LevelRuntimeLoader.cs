using System.Collections.Generic;
using UnityEngine;

namespace PlatformerLevelEditor
{
    public class LevelRuntimeLoader : MonoBehaviour
    {
        [SerializeField] LevelObjectCatalog catalog;
        [SerializeField] Transform levelRoot;
        [SerializeField] TextAsset levelJson;

        public void LoadFromJson(string json)
        {
            if (string.IsNullOrEmpty(json))
                return;
            var data = JsonUtility.FromJson<LevelData>(json);
            if (data != null)
                LoadLevel(data);
        }

        public void LoadLevel(LevelData data)
        {
            if (data == null || catalog == null)
                return;
            ClearLevel();
            var root = EnsureRoot();
            for (var i = 0; i < data.objects.Count; i++)
            {
                var entry = data.objects[i];
                if (!catalog.TryGetDefinition(entry.definitionId, out var def) || def.Prefab == null)
                    continue;
                var instance = Instantiate(def.Prefab, root);
                instance.transform.position = new Vector3(entry.position.x, entry.position.y, 0f);
                instance.transform.rotation = Quaternion.Euler(0f, 0f, entry.rotationZ);
                var placed = instance.GetComponent<PlacedLevelObject>();
                if (placed == null)
                    placed = instance.AddComponent<PlacedLevelObject>();
                placed.Initialize(entry.definitionId, entry.customDataJson);
            }
        }

        void Start()
        {
            if (levelJson != null)
                LoadFromJson(levelJson.text);
        }

        public void ClearLevel()
        {
            var root = levelRoot != null ? levelRoot : transform;
            var toDestroy = new List<GameObject>();
            for (var i = 0; i < root.childCount; i++)
                toDestroy.Add(root.GetChild(i).gameObject);
            for (var i = 0; i < toDestroy.Count; i++)
            {
                if (Application.isPlaying)
                    Destroy(toDestroy[i]);
                else
                    DestroyImmediate(toDestroy[i]);
            }
        }

        Transform EnsureRoot()
        {
            if (levelRoot != null)
                return levelRoot;
            levelRoot = transform;
            return levelRoot;
        }
    }
}
