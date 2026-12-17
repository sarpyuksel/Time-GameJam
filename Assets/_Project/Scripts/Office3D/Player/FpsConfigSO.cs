using UnityEngine;

namespace Jam.Office3D.Player
{
    /// <summary>FPS hareket ve bakış ayarları. Değerler Inspector'dan ayarlanır.</summary>
    [CreateAssetMenu(menuName = "Jam/Config/FPS Config", fileName = "FpsConfig")]
    public sealed class FpsConfigSO : ScriptableObject
    {
        [field: SerializeField] public float WalkSpeed { get; private set; } = 2.2f;
        [field: SerializeField] public float LookSensitivity { get; private set; } = 0.08f;   // derece / piksel
        [field: SerializeField] public float PitchClamp { get; private set; } = 80f;
        [field: SerializeField] public float Gravity { get; private set; } = -20f;
        [field: SerializeField] public float GroundStickVelocity { get; private set; } = -2f; // yerdeyken aşağı baskı
        [field: SerializeField] public float BobAmplitude { get; private set; } = 0.03f;
        [field: SerializeField] public float BobFrequency { get; private set; } = 7f;
        [field: SerializeField] public float BobReturnSpeed { get; private set; } = 8f;       // durunca kafa ortaya döner
    }
}
