using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>Sahnede paylaşılan Kaset 1 efektleri (her biri bir FxBurst).</summary>
    internal sealed class K1Fx
    {
        public FxBurst Dust, Stomp, Door, Plate, Score;
    }

    /// <summary>
    /// Cila efektlerini kurar (yalnız Editor): küçük kare parçacıklar (piksel hissi), küçülerek sönerler;
    /// bazılarında genişleyen halka ve ekran sarsıntısı. Renkler gün batımı paletinden.
    /// </summary>
    internal static class K1FxBuilder
    {
        private const string UrpSpriteUnlit = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";

        private struct Spec
        {
            public Color[] Colors;
            public int Count;
            public Vector2 Speed, Life, Size;
            public float Gravity;
            public bool AllDirections;   // false: yukarı koni
            public float ConeAngle;
            public float Spread;         // çıkış noktasının yatay yayılımı
            public float Shake;
            public Color Ring;           // alpha 0 → halka yok
            public float RingScale;
        }

        private static readonly Color Sand = new Color(0.85f, 0.72f, 0.55f);
        private static readonly Color Orange = new Color(1f, 0.55f, 0.2f);
        private static readonly Color Yellow = new Color(1f, 0.85f, 0.3f);
        private static readonly Color Pink = new Color(1f, 0.45f, 0.65f);
        private static readonly Color Ice = new Color(0.65f, 0.88f, 1f);

        public static K1Fx Build(Transform root)
        {
            Transform fx = SetupSandboxBilge.Child(root, "FX");
            return new K1Fx
            {
                Dust = Burst(fx, "FX_Dust", new Spec
                {
                    Colors = new[] { Sand, Color.white }, Count = 7, Speed = new Vector2(1f, 2.5f), Life = new Vector2(0.2f, 0.4f),
                    Size = new Vector2(0.12f, 0.25f), Gravity = 0.3f, ConeAngle = 75f, Spread = 0.5f
                }),
                Stomp = Burst(fx, "FX_Stomp", new Spec
                {
                    Colors = new[] { Color.white, Yellow, Orange }, Count = 16, Speed = new Vector2(3f, 7f), Life = new Vector2(0.25f, 0.5f),
                    Size = new Vector2(0.15f, 0.3f), Gravity = 1.2f, ConeAngle = 65f, Spread = 0.6f, Shake = 0.5f,
                    Ring = new Color(1f, 1f, 1f, 0.7f), RingScale = 2.4f
                }),
                Door = Burst(fx, "FX_Door", new Spec
                {
                    Colors = new[] { Sand, new Color(0.6f, 0.55f, 0.5f) }, Count = 22, Speed = new Vector2(1f, 3.5f), Life = new Vector2(0.4f, 0.8f),
                    Size = new Vector2(0.15f, 0.35f), Gravity = 0.2f, ConeAngle = 80f, Spread = 1.2f, Shake = 0.45f
                }),
                Plate = Burst(fx, "FX_Plate", new Spec
                {
                    Colors = new[] { Yellow, new Color(0.4f, 1f, 0.5f), Color.white }, Count = 18, Speed = new Vector2(2f, 5f), Life = new Vector2(0.3f, 0.6f),
                    Size = new Vector2(0.12f, 0.25f), Gravity = 0.8f, ConeAngle = 45f, Spread = 1.4f, Shake = 0.15f,
                    Ring = new Color(0.4f, 1f, 0.5f, 0.6f), RingScale = 3.5f
                }),
                Score = Burst(fx, "FX_Score", new Spec
                {
                    Colors = new[] { Orange, Pink, Yellow, Color.white }, Count = 28, Speed = new Vector2(3f, 8f), Life = new Vector2(0.4f, 0.8f),
                    Size = new Vector2(0.15f, 0.3f), Gravity = 1f, AllDirections = true, Shake = 0.35f,
                    Ring = new Color(1f, 0.85f, 0.3f, 0.7f), RingScale = 4f
                }),
            };
        }

        /// <summary>Top prefab'ının içindeki buz efekti (donunca/çözülünce). Varsa yeniden kurmaz.</summary>
        public static FxBurst EnsureFreezeFx(Transform ball)
        {
            Transform existing = ball.Find("FX_Freeze");
            if (existing != null && existing.TryGetComponent(out FxBurst found)) return found;
            return Burst(ball, "FX_Freeze", new Spec
            {
                Colors = new[] { Ice, Color.white }, Count = 12, Speed = new Vector2(2f, 4.5f), Life = new Vector2(0.2f, 0.45f),
                Size = new Vector2(0.1f, 0.22f), Gravity = 0f, AllDirections = true,
                Ring = new Color(Ice.r, Ice.g, Ice.b, 0.8f), RingScale = 3f
            });
        }

        /// <summary>Topun uçarken bıraktığı kısa iz.</summary>
        public static void EnsureTrail(GameObject ball)
        {
            var trail = K1SetupUtil.GetOrAdd<TrailRenderer>(ball);
            trail.time = 0.15f;
            trail.minVertexDistance = 0.05f;
            trail.widthMultiplier = 0.55f;
            trail.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Orange, 1f) },
                             new[] { new GradientAlphaKey(0.6f, 0f), new GradientAlphaKey(0f, 1f) });
            trail.colorGradient = gradient;
            trail.sharedMaterial = Material();
            trail.sortingLayerName = "Props";
            trail.sortingOrder = -1; // topun arkasında
        }

        private static FxBurst Burst(Transform parent, string fxName, Spec s)
        {
            var go = new GameObject(fxName);
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(s.Life.x, s.Life.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(s.Speed.x, s.Speed.y);
            main.startSize = new ParticleSystem.MinMaxCurve(s.Size.x, s.Size.y);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(Palette(s.Colors)) { mode = ParticleSystemGradientMode.RandomColor };
            main.gravityModifier = s.Gravity;
            main.maxParticles = 200;

            var emission = ps.emission;
            emission.rateOverTime = 0f;

            var shape = ps.shape;
            if (s.AllDirections)
            {
                shape.shapeType = ParticleSystemShapeType.Circle;
                shape.radius = 0.1f;
            }
            else
            {
                shape.shapeType = ParticleSystemShapeType.Cone;
                shape.angle = s.ConeAngle;
                shape.radius = Mathf.Max(0.01f, s.Spread * 0.5f);
                shape.rotation = new Vector3(-90f, 0f, 0f); // koni +Y'ye baksın
            }

            var shrink = ps.sizeOverLifetime;
            shrink.enabled = true;
            shrink.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sharedMaterial = Material();
            renderer.sortingLayerName = "FX";
            renderer.sortingOrder = 15;

            var burst = go.AddComponent<FxBurst>();
            K1SetupUtil.Set(burst, "particles", ps);
            K1SetupUtil.SetInt(burst, "count", s.Count);

            if (s.Ring.a > 0f)
            {
                SpriteRenderer ring = K1SandboxActors.Sprite(go.transform, "Ring", Vector2.one, s.Ring, "FX");
                ring.sprite = K1SetupUtil.PlaceholderSprite("PH_Circle", true);
                ring.enabled = false;
                K1SetupUtil.Set(burst, "ring", ring);
                K1SetupUtil.SetFloat(burst, "ringScale", s.RingScale);
            }
            if (s.Shake > 0f)
            {
                K1SetupUtil.Set(burst, "impulse", go.AddComponent<CinemachineImpulseSource>());
                K1SetupUtil.SetFloat(burst, "shakeForce", s.Shake);
            }
            else K1SetupUtil.SetFloat(burst, "shakeForce", 0f);
            return burst;
        }

        private static Material Material() =>
            AssetDatabase.LoadAssetAtPath<Material>(UrpSpriteUnlit) ?? AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");

        private static Gradient Palette(Color[] colors)
        {
            var g = new Gradient { mode = GradientMode.Fixed };
            var keys = new GradientColorKey[colors.Length];
            for (int i = 0; i < colors.Length; i++) keys[i] = new GradientColorKey(colors[i], (i + 1f) / colors.Length);
            g.SetKeys(keys, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return g;
        }
    }
}
