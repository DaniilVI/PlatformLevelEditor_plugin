using System.Collections.Generic;
using UnityEngine;

namespace PlatformerLevelEditor.Gameplay
{
    [RequireComponent(typeof(Collider2D))]
    public class PressureButton : MonoBehaviour
    {
        [SerializeField] string targetGroupId = "default";
        [SerializeField] bool stayPressed = true;
        [SerializeField] string activatorTag = "Player";

        bool pressed;

        public string TargetGroupId => targetGroupId;
        public bool IsPressed => pressed;

        void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null)
                col.isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(activatorTag) || pressed)
                return;
            pressed = true;
            Gate.NotifyGroup(targetGroupId, true);
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (stayPressed || !other.CompareTag(activatorTag))
                return;
            pressed = false;
            Gate.NotifyGroup(targetGroupId, false);
        }
    }
}
