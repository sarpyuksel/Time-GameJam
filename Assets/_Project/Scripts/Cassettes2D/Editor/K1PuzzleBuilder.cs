using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Oda 2 bulmacası (yalnız Editor): Koşucu'nun üstündeki saçağın tepesine basınç plakası, odanın sonuna kayan kapı.
    /// Topu yaylı nişanla plakaya atınca kapı yukarı kayar ve Oda 3'e geçilir.
    /// </summary>
    internal static class K1PuzzleBuilder
    {
        private static readonly Color PlateColor = new Color(1f, 0.8f, 0.2f);
        private static readonly Color DoorColor = new Color(0.25f, 0.55f, 0.6f);
        private static readonly Color LipColor = new Color(0.3f, 0.2f, 0.18f);

        /// <param name="plateCenterX">Plakanın ortası (x).</param>
        /// <param name="plateTop">Plakanın oturduğu yüzey (saçağın üstü, y).</param>
        /// <param name="doorX">Kapının sol kenarı (x); kapı zeminden (y=1) 3 tile yüksek, üstü tavana kadar duvar.</param>
        public static MonoBehaviour[] Build(Transform level, float plateCenterX, float plateTop, float doorX, float ceiling, K1Fx fx)
        {
            int ground = K1SetupUtil.Layer("Ground2D");
            AudioCueEventSO playSfx = K1SetupUtil.Evt<AudioCueEventSO>("EVT_PlaySfx");

            // Kapı + üstündeki duvar (topla tırmanıp aşılamasın diye tavana kadar).
            SetupSandboxBilge.Block(level, "R2_GateWall", doorX, 4f, 1f, ceiling - 4f, LipColor, ground);
            GameObject doorGo = SetupSandboxBilge.Block(level, "R2_Door", doorX, 1f, 1f, 3f, DoorColor, ground);
            doorGo.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            var door = doorGo.AddComponent<SlidingDoor>();
            K1SetupUtil.Set(door, "playSfx", playSfx);
            K1SetupUtil.Set(door, "openFx", fx.Door);
            Stripe(doorGo.transform, PlateColor); // kapı ile plaka aynı renk işaret: "bu ikisi bağlı"

            // Plaka: iki yanında topu tutan küçük kenarlar.
            const float Width = 3f;
            float left = plateCenterX - Width * 0.5f;
            SetupSandboxBilge.Block(level, "R2_PlateLipL", left - 0.3f, plateTop, 0.3f, 0.6f, LipColor, ground);
            SetupSandboxBilge.Block(level, "R2_PlateLipR", left + Width, plateTop, 0.3f, 0.6f, LipColor, ground);

            var plateGo = new GameObject("R2_PressurePlate");
            plateGo.transform.SetParent(level, false);
            plateGo.transform.position = new Vector3(plateCenterX, plateTop + 0.3f, 0f);
            var trigger = plateGo.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(Width - 0.1f, 0.6f);
            SpriteRenderer visual = K1SandboxActors.Sprite(plateGo.transform, "Visual", new Vector2(Width - 0.2f, 0.2f), PlateColor, "Props");
            visual.transform.localPosition = new Vector3(0f, -0.2f, 0f);

            var plate = plateGo.AddComponent<PressurePlate>();
            K1SetupUtil.Set(plate, "plateVisual", visual);
            K1SetupUtil.Set(plate, "playSfx", playSfx);
            K1SetupUtil.Set(plate, "pressFx", fx.Plate);
            K1SandboxActors.AddListener(plate, "onPressed", door.Open);
            return new MonoBehaviour[] { plate, door };
        }

        private static void Stripe(Transform door, Color color)
        {
            SpriteRenderer stripe = K1SandboxActors.Sprite(door, "Stripe", new Vector2(1f, 0.12f), color, "Props");
            stripe.transform.localPosition = Vector3.zero; // kapı ölçekli (1×3): yerel ölçü dünya ölçüsüne bölünür
            stripe.transform.localScale = new Vector3(1f, 0.12f / 3f, 1f);
        }
    }
}
