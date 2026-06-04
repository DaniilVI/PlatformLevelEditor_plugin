using UnityEngine;

namespace PlatformerLevelEditor.Gameplay
{
    public class SpawnPoint : MonoBehaviour
    {
        [SerializeField] string spawnId = "player";

        public string SpawnId => spawnId;

        public Vector2 Position => transform.position;
    }
}
