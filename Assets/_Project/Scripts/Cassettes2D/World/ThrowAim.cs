using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Fareyle nişan: imlecin yönü atış yönü, oyuncuya uzaklığı atış gücü (minThrowSpeed..maxThrowSpeed).
    /// BallThrower basılı tutarken ShowPreview, bırakınca TryGetVelocity ile atar.
    /// </summary>
    public sealed class ThrowAim : MonoBehaviour
    {
        [Tooltip("Controls_2D_UI → Player2D/Aim (Value, Vector2, <Pointer>/position).")]
        [SerializeField] private InputActionReference aimAction;
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Transform throwOrigin;
        [Tooltip("Opsiyonel: nişan alırken topun izleyeceği yayı çizer.")]
        [SerializeField] private ThrowArcPreview arcPreview;
        [Tooltip("İmleç oyuncunun dibindeyken atış hızı.")]
        [SerializeField] private float minThrowSpeed = 6f;
        [Tooltip("İmleç maxAimDistance kadar (ya da daha) uzaktayken atış hızı.")]
        [SerializeField] private float maxThrowSpeed = 22f;
        [SerializeField] private float maxAimDistance = 10f;

        private void Awake()
        {
            if (aimAction == null || aimCamera == null || throwOrigin == null)
                Debug.LogError($"{name}: aimAction / aimCamera / throwOrigin atanmamış", this);
        }

        private void OnEnable() { if (aimAction != null) aimAction.action.Enable(); }

        private void OnDisable() => HidePreview();

        /// <summary>İmlece göre atış hızı. İmleç tam oyuncunun üstündeyse false.</summary>
        public bool TryGetVelocity(out Vector2 velocity)
        {
            velocity = Vector2.zero;
            if (aimAction == null || aimCamera == null || throwOrigin == null) return false;

            Vector2 screen = aimAction.action.ReadValue<Vector2>();
            Vector2 world = aimCamera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -aimCamera.transform.position.z));
            Vector2 offset = world - (Vector2)throwOrigin.position;
            if (offset.sqrMagnitude < 0.0001f) return false;

            float power = Mathf.Clamp01(offset.magnitude / Mathf.Max(0.1f, maxAimDistance));
            velocity = offset.normalized * Mathf.Lerp(minThrowSpeed, maxThrowSpeed, power);
            return true;
        }

        public void ShowPreview(float gravityScale)
        {
            if (arcPreview == null) return;
            if (TryGetVelocity(out Vector2 v)) arcPreview.Show(throwOrigin.position, v, Physics2D.gravity * gravityScale);
            else arcPreview.Hide();
        }

        public void HidePreview() { if (arcPreview != null) arcPreview.Hide(); }
    }
}
