using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Final "Son Saniye" (yalnız Editor): pota, şut saati HUD'u, saati başlatan tetik bölgesi, ödül (CassetteGoal) ve 2D hayalet.
    /// Pota verilen katın üstünde durur; panya backboardX'te, çember atıcıya doğru (shooterDir: +1 = atıcı sağda).
    /// </summary>
    internal static class K1Room3Builder
    {
        public static ShotClock Build(Transform root, PlayerRespawner player, InputLockSO inputLock, AudioCueEventSO playSfx,
            float backboardX, float floorTop, int shooterDir, Vector2 goalPosition, Rect clockZone, FxBurst scoreFx, out TriggerZone zone)
        {
            Transform props = SetupSandboxBilge.Child(root, "Final_Props");
            int ground = K1SetupUtil.Layer("Ground2D");
            float d = Mathf.Sign(shooterDir);

            // Panya (zeminden 3..7 yukarı), ön çember (4 yukarı, panyadan 2.2 atıcıya doğru), file ve skor trigger'ı.
            SetupSandboxBilge.Block(props, "Backboard", backboardX - 0.2f, floorTop + 3f, 0.4f, 4f, Color.white, ground);
            SetupSandboxBilge.Block(props, "RimFront", backboardX + d * 2.2f - 0.1f, floorTop + 4f, 0.2f, 0.2f, new Color(1f, 0.35f, 0.1f), ground);
            SpriteRenderer net = K1SandboxActors.Sprite(props, "Net", new Vector2(2f, 0.8f), new Color(1f, 1f, 1f, 0.6f), "Props");
            net.transform.position = new Vector3(backboardX + d * 1.2f, floorTop + 3.4f, 0f);

            var hoopGo = new GameObject("Hoop");
            hoopGo.transform.SetParent(props, false);
            hoopGo.transform.position = new Vector3(backboardX + d * 1.2f, floorTop + 3.5f, 0f);
            var hoopCol = hoopGo.AddComponent<BoxCollider2D>();
            hoopCol.isTrigger = true;
            hoopCol.size = new Vector2(1.8f, 0.4f);
            var hoop = hoopGo.AddComponent<BasketHoop>();
            K1SetupUtil.Set(hoop, "net", net.transform);
            K1SetupUtil.Set(hoop, "playSfx", playSfx);
            K1SetupUtil.Set(hoop, "scoreFx", scoreFx);

            CassetteGoal goal = BuildGoal(props, inputLock, playSfx, goalPosition);
            K1EndScreenBuilder.Build(root, goal);
            TMP_Text display = BuildHud(root);

            var clockGo = new GameObject("ShotClock");
            clockGo.transform.SetParent(props, false);
            var clock = clockGo.AddComponent<ShotClock>();
            K1SetupUtil.Set(clock, "display", display);
            K1SetupUtil.Set(clock, "respawner", player);
            K1SetupUtil.Set(clock, "goal", goal);
            K1SetupUtil.Set(clock, "playSfx", playSfx);
            K1SandboxActors.AddListener(hoop, "onScored", clock.OnScored);

            // Saat odaya girince değil, pota katına çıkınca başlar.
            var zoneGo = new GameObject("ClockStartZone");
            zoneGo.transform.SetParent(props, false);
            zoneGo.transform.position = clockZone.center;
            var zoneCol = zoneGo.AddComponent<BoxCollider2D>();
            zoneCol.isTrigger = true;
            zoneCol.size = clockZone.size;
            zone = zoneGo.AddComponent<TriggerZone>();
            K1SandboxActors.AddListener(zone, "onEntered", clock.StartClock);
            return clock;
        }

        private static CassetteGoal BuildGoal(Transform props, InputLockSO inputLock, AudioCueEventSO playSfx, Vector2 position)
        {
            var ghostGo = new GameObject("Ghost2D");
            ghostGo.transform.SetParent(props, false);
            ghostGo.transform.position = position + new Vector2(1.6f, 0f);
            SpriteRenderer ghostSprite = K1SandboxActors.Sprite(ghostGo.transform, "Sprite", new Vector2(0.9f, 1.5f), new Color(0.7f, 0.85f, 1f), "FX");
            var ghost = ghostGo.AddComponent<Ghost2D>();
            K1SetupUtil.Set(ghost, "sprite", ghostSprite);

            var goalGo = new GameObject("CassetteGoal");
            goalGo.transform.SetParent(props, false);
            goalGo.transform.position = position;
            goalGo.AddComponent<CircleCollider2D>().radius = 0.6f;
            SpriteRenderer reward = K1SandboxActors.Sprite(goalGo.transform, "Reward", new Vector2(0.75f, 0.75f), new Color(1f, 0.55f, 0.75f), "Props");

            var goal = goalGo.AddComponent<CassetteGoal>();
            K1SetupUtil.Set(goal, "cassette", K1SetupUtil.Load<CassetteDefinitionSO>(K1SetupUtil.Root + "/ScriptableObjects/Cassettes/CAS_1_Basketball.asset"));
            K1SetupUtil.Set(goal, "cassetteCompleted", K1SetupUtil.Evt<CassetteEventSO>("EVT_CassetteCompleted"));
            K1SetupUtil.Set(goal, "inputLock", inputLock);
            K1SetupUtil.Set(goal, "ghost", ghost);
            K1SetupUtil.Set(goal, "rewardVisual", reward.gameObject);
            K1SetupUtil.SetBool(goal, "startActive", false);
            K1SetupUtil.Set(goal, "playSfx", playSfx);
            K1SetupUtil.SetArray(goal, "celebration", K1ConfettiBuilder.Build(goalGo.transform, goalGo.transform.position + Vector3.up * 0.3f));
            return goal;
        }

        private static TMP_Text BuildHud(Transform root)
        {
            var canvasGo = new GameObject("HUD_ShotClock");
            canvasGo.transform.SetParent(root, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var textGo = new GameObject("ClockText", typeof(RectTransform));
            textGo.transform.SetParent(canvasGo.transform, false);
            var rt = (RectTransform)textGo.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -30f);
            rt.sizeDelta = new Vector2(500f, 140f);
            var text = textGo.AddComponent<TextMeshProUGUI>();
            text.text = "00:24";
            text.fontSize = 110;
            text.alignment = TextAlignmentOptions.Center;
            text.color = new Color(1f, 0.25f, 0.15f);
            return text;
        }
    }
}
