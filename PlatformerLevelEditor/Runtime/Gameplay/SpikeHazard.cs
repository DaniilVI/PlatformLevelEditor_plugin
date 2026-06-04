using UnityEngine;

namespace PlatformerLevelEditor.Gameplay
{
    [RequireComponent(typeof(Collider2D))]
    public class SpikeHazard : MonoBehaviour
    {
        [SerializeField] int damage = 1;
        [SerializeField] string playerTag = "Player";

        public int Damage => damage;

        void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null)
                col.isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(playerTag))
                return;
            var damageable = other.GetComponent<IDamageable>();
            damageable?.ApplyDamage(damage);
        }
    }

    public interface IDamageable
    {
        void ApplyDamage(int amount);
    }
}
