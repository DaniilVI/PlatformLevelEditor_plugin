using UnityEngine;

namespace PlatformerLevelEditor.Gameplay
{
    [RequireComponent(typeof(Collider2D))]
    public class MovingPlatform : MonoBehaviour
    {
        [SerializeField] Transform pointA;
        [SerializeField] Transform pointB;
        [SerializeField] float speed = 2f;
        [SerializeField] float waitAtEnds = 0.5f;

        float waitTimer;
        int direction = 1;
        float t;

        void Update()
        {
            if (pointA == null || pointB == null)
                return;
            if (waitTimer > 0f)
            {
                waitTimer -= Time.deltaTime;
                return;
            }
            t += direction * speed * Time.deltaTime / Vector3.Distance(pointA.position, pointB.position);
            if (t >= 1f)
            {
                t = 1f;
                direction = -1;
                waitTimer = waitAtEnds;
            }
            else if (t <= 0f)
            {
                t = 0f;
                direction = 1;
                waitTimer = waitAtEnds;
            }
            transform.position = Vector3.Lerp(pointA.position, pointB.position, t);
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.transform.parent == transform)
                return;
            collision.transform.SetParent(transform);
        }

        void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.transform.parent == transform)
                collision.transform.SetParent(null);
        }
    }
}
