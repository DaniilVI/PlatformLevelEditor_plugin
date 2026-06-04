using System;
using UnityEngine;

namespace PlatformerLevelEditor
{
    [Serializable]
    public class LevelObjectEntry
    {
        public string definitionId;
        public Vector2 position;
        public float rotationZ;
        public string customDataJson;

        public LevelObjectEntry()
        {
            definitionId = string.Empty;
            customDataJson = string.Empty;
        }

        public LevelObjectEntry(string id, Vector2 pos, float rot, string data)
        {
            definitionId = id;
            position = pos;
            rotationZ = rot;
            customDataJson = data ?? string.Empty;
        }
    }
}
