using Jam.Core.State;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Office3D.Diagnostics
{
    /// <summary>
    /// Yalnız Editor ve Development Build: F1 beat HUD'unu açar/kapatır, PageUp sonraki beat'e geçer (AdvanceTo).
    /// IMGUI ile çizilir: RetroScreen dokusuna girmez, tam çözünürlükte keskin kalır. Release build'de hiçbir şey yapmaz.
    /// </summary>
    public sealed class DebugBeatHud : MonoBehaviour
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private InputActionReference toggleAction;
        [SerializeField] private InputActionReference nextBeatAction;
        [SerializeField] private bool visibleOnStart = true;
        [SerializeField] private Rect area = new Rect(12f, 12f, 360f, 84f);
        [SerializeField] private int fontSize = 18;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private bool visible;
        private GUIStyle style;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (toggleAction == null) Debug.LogError($"{name}: toggleAction atanmamış", this);
            if (nextBeatAction == null) Debug.LogError($"{name}: nextBeatAction atanmamış", this);
            visible = visibleOnStart;
        }

        private void OnEnable()
        {
            if (toggleAction != null)
            {
                toggleAction.action.Enable();
                toggleAction.action.performed += OnToggle;
            }
            if (nextBeatAction != null)
            {
                nextBeatAction.action.Enable();
                nextBeatAction.action.performed += OnNextBeat;
            }
        }

        private void OnDisable()
        {
            if (toggleAction != null) toggleAction.action.performed -= OnToggle;
            if (nextBeatAction != null) nextBeatAction.action.performed -= OnNextBeat;
        }

        private void OnToggle(InputAction.CallbackContext _) => visible = !visible;

        private void OnNextBeat(InputAction.CallbackContext _)
        {
            if (timeline == null) return;
            StoryBeat next = NextDefined(timeline.CurrentBeat);
            if (next != timeline.CurrentBeat) timeline.AdvanceTo(next);
        }

        private static StoryBeat NextDefined(StoryBeat current)
        {
            StoryBeat best = current;
            foreach (StoryBeat beat in (StoryBeat[])System.Enum.GetValues(typeof(StoryBeat)))
            {
                if (beat > current && (best == current || beat < best)) best = beat;
            }
            return best;
        }

        private void OnGUI()
        {
            if (!visible || timeline == null) return;
            style ??= new GUIStyle(GUI.skin.box) { fontSize = fontSize, alignment = TextAnchor.UpperLeft };
            StoryBeat beat = timeline.CurrentBeat;
            GUI.Box(area,
                $"Beat: {beat} ({(int)beat})\nGhost: {timeline.GhostStage} | Cassettes: {StoryBeats.CompletedCassettes(beat)}/3\n[F1] HUD  [PgUp] next beat",
                style);
        }
#endif
    }
}
