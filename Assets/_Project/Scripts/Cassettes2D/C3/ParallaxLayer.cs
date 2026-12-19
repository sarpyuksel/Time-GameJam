using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Kamera hareketine göre arka plan katmanını kaydırır (LateUpdate).
    /// </summary>
    public sealed class ParallaxLayer : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float factorX = 0.7f;
        [SerializeField] private float factorY = 0.2f;

        private Vector3 layerStartPos;
        private Vector3 cameraStartPos;

        private void Awake()
        {
            if (cameraTransform == null) Debug.LogError($"{name}: cameraTransform atanmamış", this);
            layerStartPos = transform.position;
            cameraStartPos = cameraTransform != null ? cameraTransform.position : Vector3.zero;
        }

        private void LateUpdate()
        {
            if (cameraTransform == null) return;
            Vector3 delta = cameraTransform.position - cameraStartPos;
            transform.position = new Vector3(
                layerStartPos.x + delta.x * factorX,
                layerStartPos.y + delta.y * factorY,
                layerStartPos.z);
        }
    }
}
