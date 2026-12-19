using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Akasya dal ucu tek yönlü platform (Ground2D). Alttan zıplanır, üstünde durulur.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D), typeof(PlatformEffector2D))]
    public sealed class BranchPlatform : MonoBehaviour
    {
        [SerializeField] private bool useOneWay = true;
        [SerializeField] private float surfaceArc = 160f;
        [SerializeField] private float rotationalOffset;

        private void Awake()
        {
            BoxCollider2D box = GetComponent<BoxCollider2D>();
            box.isTrigger = false;
            box.usedByEffector = true;

            PlatformEffector2D effector = GetComponent<PlatformEffector2D>();
            effector.useOneWay = useOneWay;
            effector.surfaceArc = surfaceArc;
            effector.rotationalOffset = rotationalOffset;
            effector.useColliderMask = false;

            int groundLayer = LayerMask.NameToLayer("Ground2D");
            if (groundLayer >= 0 && gameObject.layer != groundLayer)
                gameObject.layer = groundLayer;
        }
    }
}
