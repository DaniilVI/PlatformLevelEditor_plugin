using System.Collections.Generic;
using UnityEngine;

namespace PlatformerLevelEditor.Gameplay
{
    [RequireComponent(typeof(Collider2D))]
    public class Gate : MonoBehaviour
    {
        static readonly Dictionary<string, List<Gate>> Registry = new Dictionary<string, List<Gate>>();

        [SerializeField] string groupId = "default";
        [SerializeField] bool openWhenActivated = true;

        Collider2D gateCollider;
        bool isOpen;

        void Awake()
        {
            gateCollider = GetComponent<Collider2D>();
            Register();
            ApplyState(false);
        }

        void OnDestroy()
        {
            Unregister();
        }

        void Register()
        {
            if (!Registry.TryGetValue(groupId, out var list))
            {
                list = new List<Gate>();
                Registry[groupId] = list;
            }
            if (!list.Contains(this))
                list.Add(this);
        }

        void Unregister()
        {
            if (!Registry.TryGetValue(groupId, out var list))
                return;
            list.Remove(this);
            if (list.Count == 0)
                Registry.Remove(groupId);
        }

        public static void NotifyGroup(string group, bool activated)
        {
            if (!Registry.TryGetValue(group, out var list))
                return;
            for (var i = 0; i < list.Count; i++)
                list[i].ApplyState(activated);
        }

        void ApplyState(bool activated)
        {
            var shouldOpen = openWhenActivated ? activated : !activated;
            isOpen = shouldOpen;
            if (gateCollider != null)
                gateCollider.enabled = !shouldOpen;
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                var c = sr.color;
                c.a = shouldOpen ? 0.35f : 1f;
                sr.color = c;
            }
        }
    }
}
