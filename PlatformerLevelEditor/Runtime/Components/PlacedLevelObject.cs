using UnityEngine;

namespace PlatformerLevelEditor
{
    [DisallowMultipleComponent]
    public class PlacedLevelObject : MonoBehaviour
    {
        [SerializeField] string definitionId;
        [SerializeField] string instanceCustomData;

        public string DefinitionId => definitionId;
        public string InstanceCustomData => instanceCustomData;

        public void Initialize(string id, string customData)
        {
            definitionId = id;
            instanceCustomData = customData ?? string.Empty;
        }

        public Vector2 GetSnappedPosition(float cellSize)
        {
            var p = transform.position;
            return LevelGrid.Snap(new Vector2(p.x, p.y), cellSize);
        }
    }
}
