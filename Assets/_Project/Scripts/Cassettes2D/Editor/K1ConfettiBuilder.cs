using UnityEditor;
using UnityEngine;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Ödül anı konfetisi (yalnız Editor): ödülden yukarı fışkıran patlama + ekranın üstünden dökülen yağmur.
    /// Renkli küçük kareler (2–5 px), yavaşça süzülerek düşer. CassetteGoal.celebration'a bağlanır.
    /// </summary>
    internal static class K1ConfettiBuilder
    {
        private const string UrpSpriteUnlit = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";

        // Gün batımı paleti: turuncu, pembe, sarı, turkuaz, beyaz.
        private static readonly Color[] Palette =
        {
            new Color(1f, 0.45f, 0.1f), new Color(1f, 0.4f, 0.7f), new Color(1f, 0.85f, 0.2f),
            new Color(0.2f, 0.8f, 0.8f), Color.white
        };

        public static ParticleSystem[] Build(Transform parent, Vector3 burstPosition)
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(UrpSpriteUnlit)
                                ?? AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");

            ParticleSystem burst = Create(parent, "Confetti_Burst", burstPosition, material);
            var main = burst.main;
            main.startSpeed = new ParticleSystem.MinMaxCurve(7f, 13f);
            var emission = burst.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 120), new ParticleSystem.Burst(0.25f, 60) });
            var shape = burst.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;
            shape.radius = 0.2f;
            shape.rotation = new Vector3(-90f, 0f, 0f); // koni +Y'ye (yukarı) baksın

            ParticleSystem rain = Create(parent, "Confetti_Rain", burstPosition + new Vector3(0f, 9f, 0f), material);
            var rainMain = rain.main;
            rainMain.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 2f);
            rainMain.gravityModifier = 0.6f;
            var rainEmission = rain.emission;
            rainEmission.SetBursts(new[] { new ParticleSystem.Burst(0.1f, 50), new ParticleSystem.Burst(0.4f, 50) });
            var rainShape = rain.shape;
            rainShape.shapeType = ParticleSystemShapeType.Box;
            rainShape.scale = new Vector3(30f, 0.5f, 0.1f); // ekran genişliği (30 tile)

            return new[] { burst, rain };
        }

        private static ParticleSystem Create(Transform parent, string psName, Vector3 position, Material material)
        {
            var go = new GameObject(psName);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2.5f, 3.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.3f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(RandomPalette()) { mode = ParticleSystemGradientMode.RandomColor };
            main.gravityModifier = 1.1f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 300;

            var emission = ps.emission;
            emission.rateOverTime = 0f;

            var drag = ps.limitVelocityOverLifetime; // havada süzülsün
            drag.enabled = true;
            drag.drag = 1.6f;
            drag.multiplyDragByParticleSize = false;

            var spin = ps.rotationOverLifetime;
            spin.enabled = true;
            spin.z = new ParticleSystem.MinMaxCurve(-6f, 6f);

            var flutter = ps.noise;
            flutter.enabled = true;
            flutter.strength = 0.6f;
            flutter.frequency = 0.8f;

            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            var alpha = new Gradient();
            alpha.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                          new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) });
            fade.color = alpha;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sharedMaterial = material;
            renderer.sortingLayerName = "FX";
            renderer.sortingOrder = 10;
            return ps;
        }

        private static Gradient RandomPalette()
        {
            var g = new Gradient { mode = GradientMode.Fixed };
            var keys = new GradientColorKey[Palette.Length];
            for (int i = 0; i < Palette.Length; i++) keys[i] = new GradientColorKey(Palette[i], (i + 1f) / Palette.Length);
            g.SetKeys(keys, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return g;
        }
    }
}
