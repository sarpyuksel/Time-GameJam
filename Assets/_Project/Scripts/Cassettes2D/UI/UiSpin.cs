using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>Objeyi sürekli döndürür (kaset makaraları). Zaman ölçeğinden bağımsız.</summary>
    public sealed class UiSpin : MonoBehaviour
    {
        [Tooltip("Derece/sn. Eksi = saat yönü.")]
        [SerializeField] private float degreesPerSecond = -180f;

        private void Update() => transform.Rotate(0f, 0f, degreesPerSecond * Time.unscaledDeltaTime);
    }
}
