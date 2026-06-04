using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlatformerLevelEditor
{
    [Serializable]
    public class LevelData
    {
        public string levelName = "NewLevel";
        public float gridCellSize = 1f;
        public List<LevelObjectEntry> objects = new List<LevelObjectEntry>();

        public static LevelData CreateEmpty(string name, float cellSize)
        {
            return new LevelData
            {
                levelName = name,
                gridCellSize = cellSize,
                objects = new List<LevelObjectEntry>()
            };
        }
    }
}
