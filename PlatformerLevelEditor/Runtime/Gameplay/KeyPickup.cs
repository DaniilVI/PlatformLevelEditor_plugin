using UnityEngine;

namespace PlatformerLevelEditor.Gameplay
{
    [RequireComponent(typeof(Collider2D))]
    public class KeyPickup : MonoBehaviour
    {
        [SerializeField] string keyId = "key_0";
        [SerializeField] string collectorTag = "Player";

        public string KeyId => keyId;

        void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null)
                col.isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(collectorTag))
                return;
            var inventory = other.GetComponent<IKeyInventory>();
            if (inventory == null)
                return;
            inventory.CollectKey(keyId);
            Destroy(gameObject);
        }
    }

    public interface IKeyInventory
    {
        void CollectKey(string keyId);
        bool HasKey(string keyId);
    }
}
