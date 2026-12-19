using UnityEngine;

namespace Jam.Cassettes2D.C4
{
    /// <summary>Bir fizik adımındaki konum ve dönüş kaydı (K4 "Eski Ben" izi).</summary>
    public readonly struct C4MotionSample
    {
        public readonly Vector3 Position;
        public readonly Quaternion Rotation;

        public C4MotionSample(Vector3 position, Quaternion rotation)
        {
            Position = position;
            Rotation = rotation;
        }
    }
}
