using UnityEngine;
using UnityEngine.UI;

namespace Jam.Office3D.Rendering
{
    /// <summary>
    /// Ofis kamerasını düşük çözünürlüklü, Point filtreli bir RenderTexture'a çizer ve tam ekran RawImage'da gösterir
    /// (PS1 görünümü). UI bu dokuya girmez: kendi Overlay canvas'larında keskin kalır (ARCHITECTURE §10).
    /// RenderTexture çalışma zamanında oluşturulur; asset gerekmez.
    /// </summary>
    public sealed class RetroScreen : MonoBehaviour
    {
        [SerializeField] private Camera sourceCamera;
        [SerializeField] private RawImage screen;
        [SerializeField] private Vector2Int resolution = new Vector2Int(480, 270);
        [SerializeField] private int depthBits = 24;

        private RenderTexture target;

        private void Awake()
        {
            if (sourceCamera == null) Debug.LogError($"{name}: sourceCamera atanmamış", this);
            if (screen == null) Debug.LogError($"{name}: screen atanmamış", this);
        }

        private void OnEnable()
        {
            if (sourceCamera == null || screen == null) return;

            target = new RenderTexture(resolution.x, resolution.y, depthBits)
            {
                name = "RT_Retro",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                useMipMap = false,
            };
            target.Create();
            sourceCamera.targetTexture = target;
            screen.texture = target;
            screen.enabled = true;
        }

        private void OnDisable()
        {
            if (sourceCamera != null && sourceCamera.targetTexture == target) sourceCamera.targetTexture = null;
            if (screen != null)
            {
                screen.texture = null;
                screen.enabled = false;
            }
            if (target == null) return;
            target.Release();
            Destroy(target);
            target = null;
        }
    }
}
