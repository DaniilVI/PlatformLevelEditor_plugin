using UnityEngine;

namespace PlatformerLevelEditor.Gameplay
{
    [RequireComponent(typeof(Collider2D))]
    public class LevelGoal : MonoBehaviour
    {
        [SerializeField] string playerTag = "Player";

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
            var behaviours = FindObjectsOfType<MonoBehaviour>();
            for (var i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is ILevelCompleteListener listener)
                {
                    listener.OnLevelComplete();
                    return;
                }
            }
        }
    }

    public interface ILevelCompleteListener
    {
        void OnLevelComplete();
    }
}
