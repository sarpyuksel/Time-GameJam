using UnityEngine;
using UnityEngine.UI;

namespace Jam.Cassettes2D
{
    /// <summary>Taşıma bandı (B-06): ok desenli RawImage'ın UV'sini kaydırır; kağıt gelip giderken hızlı, baskıda yavaş akar.</summary>
    public sealed class PressBelt : MonoBehaviour
    {
        [SerializeField] private PressGame game;
        [SerializeField] private RawImage belt;
        [Tooltip("Saniyede kaç desen (tile) kayar.")]
        [SerializeField] private float idleSpeed = 1.2f;
        [SerializeField] private float fastSpeed = 10f;

        private void Awake()
        {
            if (game == null || belt == null) Debug.LogError($"{name}: game / belt atanmamış", this);
        }

        private void Update()
        {
            if (belt == null || game == null) return;
            bool moving = game.Phase == PressPhase.Inbound || game.Phase == PressPhase.Outbound;
            Rect uv = belt.uvRect;
            uv.x -= (moving ? fastSpeed : idleSpeed) * Time.deltaTime;
            if (uv.x < -1000f) uv.x += 1000f;
            belt.uvRect = uv;
        }
    }
}
