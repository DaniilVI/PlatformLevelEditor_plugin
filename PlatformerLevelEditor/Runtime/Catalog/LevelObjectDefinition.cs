using UnityEngine;

namespace PlatformerLevelEditor
{
    [CreateAssetMenu(fileName = "LevelObjectDefinition", menuName = "Platformer Level Editor/Object Definition")]
    public class LevelObjectDefinition : ScriptableObject
    {
        [SerializeField] string objectId;
        [SerializeField] string displayName;
        [SerializeField] LevelObjectType objectType = LevelObjectType.Custom;
        [SerializeField] GameObject prefab;
        [SerializeField] Vector2 gridSize = Vector2.one;
        [SerializeField] bool rotatable;
        [SerializeField] string description;
        [SerializeField] string baseDefinitionId;

        public string ObjectId => objectId;
        public string DisplayName => displayName;
        public LevelObjectType ObjectType => objectType;
        public GameObject Prefab => prefab;
        public Vector2 GridSize => gridSize;
        public bool Rotatable => rotatable;
        public string Description => description;
        public string BaseDefinitionId => baseDefinitionId;

        public void SetIdentity(string id, string name, LevelObjectType type)
        {
            objectId = id;
            displayName = name;
            objectType = type;
        }

        public void SetPrefab(GameObject prefabAsset)
        {
            prefab = prefabAsset;
        }

        public void SetGridSize(Vector2 size)
        {
            gridSize = size;
        }

        public LevelObjectDefinition DuplicateAsNew(string newId, string newName)
        {
            var copy = CreateInstance<LevelObjectDefinition>();
            copy.objectId = newId;
            copy.displayName = newName;
            copy.objectType = objectType;
            copy.prefab = prefab;
            copy.gridSize = gridSize;
            copy.rotatable = rotatable;
            copy.description = description;
            copy.baseDefinitionId = string.IsNullOrEmpty(objectId) ? baseDefinitionId : objectId;
            return copy;
        }
    }
}
