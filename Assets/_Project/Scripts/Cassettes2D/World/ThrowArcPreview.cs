using System.Collections.Generic;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Atış yayı önizlemesi: topun izleyeceği parabolü noktalarla çizer, ilk çarptığı yerde büyük bir hedef noktası koyar.
    /// BallThrower nişan alırken Show(), bırakınca Hide() çağırır. Noktalar Awake'te bir kez üretilir (havuz).
    /// </summary>
    public sealed class ThrowArcPreview : MonoBehaviour
    {
        [SerializeField] private Sprite dotSprite;
        [SerializeField] private Color color = new Color(1f, 1f, 1f, 0.9f);
        [SerializeField] private Color impactColor = new Color(1f, 0.85f, 0.2f, 1f);
        [SerializeField] private int dotCount = 30;
        [Tooltip("İki nokta arası simülasyon süresi (sn).")]
        [SerializeField] private float timeStep = 0.045f;
        [SerializeField] private float dotSize = 0.22f;
        [SerializeField] private float impactSize = 0.45f;
        [Tooltip("Topun yarıçapı (dünya birimi); çarpışma bununla aranır.")]
        [SerializeField] private float ballRadius = 0.375f;
        [Tooltip("Yayı durduran layer'lar (Ground2D + rakipler). Player2D olmamalı.")]
        [SerializeField] private LayerMask hitMask;
        [SerializeField] private string sortingLayer = "FX";

        private readonly List<RaycastHit2D> hits = new List<RaycastHit2D>();
        private SpriteRenderer[] dots;
        private ContactFilter2D filter;
        private bool visible;

        private void Awake()
        {
            if (dotSprite == null) Debug.LogError($"{name}: dotSprite atanmamış", this);
            filter = new ContactFilter2D { useTriggers = false, useLayerMask = true, layerMask = hitMask };

            dots = new SpriteRenderer[dotCount + 1]; // son eleman: çarpma noktası
            for (int i = 0; i < dots.Length; i++)
            {
                var go = new GameObject(i < dotCount ? "Dot" : "Impact");
                go.transform.SetParent(transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = dotSprite;
                sr.sortingLayerName = sortingLayer;
                sr.sortingOrder = 20;
                sr.enabled = false;
                dots[i] = sr;
            }
        }

        /// <summary>origin'den velocity ile atılan ve gravity ile düşen topun yolunu çizer.</summary>
        public void Show(Vector2 origin, Vector2 velocity, Vector2 gravity)
        {
            visible = true;
            Vector2 previous = origin;
            int shown = 0;
            bool impact = false;
            Vector2 impactPoint = origin;

            for (int i = 1; i <= dotCount; i++)
            {
                float t = i * timeStep;
                Vector2 point = origin + velocity * t + 0.5f * t * t * gravity;
                Vector2 step = point - previous;
                float length = step.magnitude;
                if (length > 0.0001f &&
                    Physics2D.CircleCast(previous, ballRadius, step / length, filter, hits, length) > 0)
                {
                    impact = true;
                    impactPoint = hits[0].centroid;
                    break;
                }

                SpriteRenderer dot = dots[shown++];
                float k = (float)i / dotCount;
                dot.transform.position = point;
                dot.transform.localScale = Vector3.one * Mathf.Lerp(dotSize, dotSize * 0.55f, k);
                dot.color = new Color(color.r, color.g, color.b, color.a * Mathf.Lerp(1f, 0.25f, k));
                dot.enabled = true;
                previous = point;
            }

            for (int i = shown; i < dotCount; i++) dots[i].enabled = false;

            SpriteRenderer marker = dots[dotCount];
            marker.enabled = impact;
            if (!impact) return;
            marker.transform.position = impactPoint;
            marker.transform.localScale = Vector3.one * impactSize * (1f + 0.12f * Mathf.Sin(Time.time * 10f)); // nabız
            marker.color = impactColor;
        }

        public void Hide()
        {
            if (!visible || dots == null) return;
            visible = false;
            for (int i = 0; i < dots.Length; i++) dots[i].enabled = false;
        }
    }
}
