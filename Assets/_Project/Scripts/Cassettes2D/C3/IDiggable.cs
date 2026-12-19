using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>Kazma ile vurulabilen yüzey sözleşmesi.</summary>
    public interface IDiggable
    {
        bool Dig(Vector2 hitPoint, float power);
    }
}
