using UnityEngine;

namespace PlatformerLevelEditor
{
    public class LevelObjectCatalogReference : MonoBehaviour
    {
        [SerializeField] LevelObjectCatalog catalog;

        public LevelObjectCatalog Catalog => catalog;
    }
}
