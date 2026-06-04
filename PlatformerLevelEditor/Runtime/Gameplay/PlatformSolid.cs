using UnityEngine;

namespace PlatformerLevelEditor.Gameplay
{
    [RequireComponent(typeof(Collider2D))]
    public class PlatformSolid : MonoBehaviour
    {
        void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null)
                col.usedByComposite = false;
        }
    }
}
