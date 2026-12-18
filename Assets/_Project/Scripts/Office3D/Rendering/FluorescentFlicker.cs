using System.Collections;
using UnityEngine;

namespace Jam.Office3D.Rendering
{
    /// <summary>
    /// Bozuk floresan: rastgele aralıklarla kısa söner/yanar (ART_DIRECTION §3.1). BeatLightPreset'ten bağımsızdır:
    /// ışığın rengine/şiddetine dokunmaz, yalnız Light.enabled'ı ve tüpün emisyonunu (MaterialPropertyBlock) değiştirir.
    /// </summary>
    public sealed class FluorescentFlicker : MonoBehaviour
    {
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Light targetLight;
        [SerializeField] private Renderer[] tubes;
        [SerializeField] private Vector2 steadySeconds = new Vector2(2f, 7f);
        [SerializeField] private Vector2Int blinksPerBurst = new Vector2Int(2, 6);
        [SerializeField] private Vector2 blinkSeconds = new Vector2(0.03f, 0.12f);
        [SerializeField, Range(0f, 1f)] private float offEmission = 0.08f;

        private Color[] onEmission;
        private MaterialPropertyBlock block;
        private Coroutine loop;

        private void Awake()
        {
            if (targetLight == null && (tubes == null || tubes.Length == 0))
            {
                Debug.LogError($"{name}: targetLight ve tubes ikisi de atanmamış", this);
            }
            tubes ??= new Renderer[0];
            block = new MaterialPropertyBlock();
            onEmission = new Color[tubes.Length];
            for (int i = 0; i < tubes.Length; i++)
            {
                Material shared = tubes[i] != null ? tubes[i].sharedMaterial : null;
                onEmission[i] = shared != null && shared.HasProperty(EmissionId) ? shared.GetColor(EmissionId) : Color.black;
            }
        }

        private void OnEnable() => loop = StartCoroutine(Run());

        private void OnDisable()
        {
            if (loop != null) StopCoroutine(loop);
            loop = null;
            SetOn(true);
        }

        private IEnumerator Run()
        {
            while (true)
            {
                SetOn(true);
                yield return new WaitForSeconds(Random.Range(steadySeconds.x, steadySeconds.y));
                int blinks = Random.Range(blinksPerBurst.x, blinksPerBurst.y + 1);
                for (int i = 0; i < blinks; i++)
                {
                    SetOn(false);
                    yield return new WaitForSeconds(Random.Range(blinkSeconds.x, blinkSeconds.y));
                    SetOn(true);
                    yield return new WaitForSeconds(Random.Range(blinkSeconds.x, blinkSeconds.y));
                }
            }
        }

        private void SetOn(bool on)
        {
            if (targetLight != null) targetLight.enabled = on;
            for (int i = 0; i < tubes.Length; i++)
            {
                if (tubes[i] == null) continue;
                tubes[i].GetPropertyBlock(block);
                block.SetColor(EmissionId, on ? onEmission[i] : onEmission[i] * offEmission);
                tubes[i].SetPropertyBlock(block);
            }
        }
    }
}
