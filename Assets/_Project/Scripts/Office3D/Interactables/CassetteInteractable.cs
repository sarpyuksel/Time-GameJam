using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Interactables
{
    /// <summary>
    /// Masadaki kasetçalar. Hangi kasetin "Ready" beat'indeysek onu takar: EVT_CassetteEnterRequested(CAS_n).
    /// Üç kaset de aynı kasetçaları kullanır; Ready dışında etkileşim kapalıdır.
    /// </summary>
    public sealed class CassetteInteractable : InteractableBase
    {
        [SerializeField] private CassetteDefinitionSO[] cassettes;
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private CassetteEventSO cassetteEnterRequested;

        protected override void Awake()
        {
            base.Awake();
            if (cassettes == null || cassettes.Length == 0) Debug.LogError($"{name}: cassettes atanmamış", this);
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (cassetteEnterRequested == null) Debug.LogError($"{name}: cassetteEnterRequested atanmamış", this);
        }

        public override bool CanInteract(GameObject interactor) => ReadyCassette() != null;

        protected override void OnInteract(GameObject interactor)
        {
            CassetteDefinitionSO ready = ReadyCassette();
            if (ready != null && cassetteEnterRequested != null) cassetteEnterRequested.Raise(ready);
        }

        private CassetteDefinitionSO ReadyCassette()
        {
            if (timeline == null || cassettes == null) return null;
            foreach (CassetteDefinitionSO c in cassettes)
            {
                if (c != null && timeline.CurrentBeat == StoryBeats.Ready(c.Id)) return c;
            }
            return null;
        }
    }
}
