using System.Collections.Generic;
using UnityEngine;

namespace PlatformerLevelEditor
{
    [CreateAssetMenu(fileName = "LevelObjectCatalog", menuName = "Platformer Level Editor/Object Catalog")]
    public class LevelObjectCatalog : ScriptableObject
    {
        [SerializeField] List<LevelObjectDefinition> definitions = new List<LevelObjectDefinition>();

        public IReadOnlyList<LevelObjectDefinition> Definitions => definitions;

        public bool TryGetDefinition(string id, out LevelObjectDefinition definition)
        {
            definition = null;
            if (string.IsNullOrEmpty(id))
                return false;
            for (var i = 0; i < definitions.Count; i++)
            {
                if (definitions[i] != null && definitions[i].ObjectId == id)
                {
                    definition = definitions[i];
                    return true;
                }
            }
            return false;
        }

        public void AddDefinition(LevelObjectDefinition definition)
        {
            if (definition == null)
                return;
            if (TryGetDefinition(definition.ObjectId, out _))
                return;
            definitions.Add(definition);
        }

        public void RemoveDefinition(LevelObjectDefinition definition)
        {
            definitions.Remove(definition);
        }

        public void SetDefinitions(List<LevelObjectDefinition> list)
        {
            definitions = list ?? new List<LevelObjectDefinition>();
        }
    }
}
