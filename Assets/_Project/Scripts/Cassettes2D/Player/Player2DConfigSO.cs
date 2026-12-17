using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>Ortak 2D oyuncu ayarları (B-01). Üç kasetin oyuncusu aynı config'i kullanabilir.</summary>
    [CreateAssetMenu(menuName = "Jam/Config/Player2D Config", fileName = "Player2DConfig")]
    public sealed class Player2DConfigSO : ScriptableObject
    {
        [field: SerializeField] public float MoveSpeed { get; private set; } = 7f;
        [field: SerializeField] public float Acceleration { get; private set; } = 70f;
        [field: SerializeField] public float Deceleration { get; private set; } = 80f;
        [field: SerializeField, Range(0f, 1f)] public float AirControl { get; private set; } = 0.65f;

        [field: SerializeField] public float JumpHeight { get; private set; } = 3.2f;
        [field: SerializeField] public float TimeToApex { get; private set; } = 0.36f;
        [field: SerializeField] public float FallGravityMultiplier { get; private set; } = 1.9f;
        [field: SerializeField] public float MaxFallSpeed { get; private set; } = 18f;
        [field: SerializeField, Range(0f, 1f)] public float JumpCutMultiplier { get; private set; } = 0.5f;
        [field: SerializeField] public float CoyoteTime { get; private set; } = 0.1f;
        [field: SerializeField] public float JumpBufferTime { get; private set; } = 0.12f;

        [field: SerializeField] public LayerMask GroundMask { get; private set; }
        [field: SerializeField] public float GroundCheckDistance { get; private set; } = 0.06f;
    }
}
