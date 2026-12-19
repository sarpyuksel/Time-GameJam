using System.Collections;
using Jam.Core.Events;
using Jam.Core.State;
using Jam.Office3D.Interactables;
using Jam.Office3D.Sequences;
using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>
    /// Perde 1 yönetmeni (ARCHITECTURE §6.1, §7.3). A1_Elevator: SMS → kapılar açılır → A1_Coworker → A1_Chores (01:29)
    /// → 3 görev → (S-07) Act1Exit: çıkış denemesi + kilitlenme (asansör kapanır) → A2_C1_Ready + a1_cassette1_appears.
    /// Dönüş beat'inde (A2_Cn_Return) eşleşen ReturnSequence oynar; bitince nextBeat'e geçer.
    /// </summary>
    public sealed class OfficeDirector : MonoBehaviour
    {
        private const string ElevatorSms = "a1_elevator_sms";
        private const string CoworkerTalk = "a1_coworker";
        private const string Cassette1Appears = "a1_cassette1_appears";

        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private StringEventSO dialogueRequested;
        [SerializeField] private StringEventSO dialogueFinished;
        [SerializeField] private ElevatorDoors elevatorDoors;
        [SerializeField] private ChoreInteractable[] chores;
        [SerializeField] private ReturnSequence[] returnSequences;
        [SerializeField] private Act1Exit act1Exit;
        [SerializeField] private float smsDelay = 1.5f;

        private bool smsRequested;
        private Coroutine smsRoutine;
        private ReturnSequence playingReturn;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged atanmamış", this);
            if (dialogueRequested == null) Debug.LogError($"{name}: dialogueRequested atanmamış", this);
            if (dialogueFinished == null) Debug.LogError($"{name}: dialogueFinished atanmamış", this);
            if (elevatorDoors == null) Debug.LogError($"{name}: elevatorDoors atanmamış", this);
            if (chores == null || chores.Length == 0) Debug.LogError($"{name}: chores atanmamış", this);
            if (returnSequences == null || returnSequences.Length == 0) Debug.LogError($"{name}: returnSequences atanmamış", this);
        }

        private void OnEnable()
        {
            if (beatChanged != null) beatChanged.Raised += OnBeatChanged;
            if (dialogueFinished != null) dialogueFinished.Raised += OnDialogueFinished;
            foreach (ChoreInteractable chore in chores) if (chore != null) chore.Completed.AddListener(OnChoreCompleted);
            if (timeline != null) ApplyBeat(timeline.CurrentBeat, true);
        }

        private void OnDisable()
        {
            if (beatChanged != null) beatChanged.Raised -= OnBeatChanged;
            if (dialogueFinished != null) dialogueFinished.Raised -= OnDialogueFinished;
            foreach (ChoreInteractable chore in chores) if (chore != null) chore.Completed.RemoveListener(OnChoreCompleted);
            if (smsRoutine != null) StopCoroutine(smsRoutine);
            if (playingReturn != null) playingReturn.Stop();
            smsRoutine = null; playingReturn = null;
        }

        private void OnBeatChanged(StoryBeat beat) => ApplyBeat(beat, false);

        /// <summary>İdempotent: OnEnable'da (instant) ve her beat değişiminde çağrılır.</summary>
        private void ApplyBeat(StoryBeat beat, bool instant)
        {
            if (beat == StoryBeat.A1_Elevator && !smsRequested && smsRoutine == null)
            {
                smsRoutine = StartCoroutine(RequestSmsAfterDelay());
            }
            // A1_Chores'ta kapıyı CoworkerExit kapatır (Murat asansöre binince); sahne o beat'te açılırsa anında kapalı.
            if (elevatorDoors != null && beat == StoryBeat.A1_Coworker) elevatorDoors.Open(instant);
            else if (elevatorDoors != null && (beat > StoryBeat.A1_Chores || (beat == StoryBeat.A1_Chores && instant))) elevatorDoors.Close(instant);
            if (beat > StoryBeat.A1_Chores)
            {
                foreach (ChoreInteractable chore in chores) if (chore != null && !chore.IsDone) chore.MarkDone(0f);
            }
            TryPlayReturn(beat);
        }

        private void TryPlayReturn(StoryBeat beat)
        {
            if (playingReturn != null || returnSequences == null) return;
            foreach (ReturnSequence sequence in returnSequences)
            {
                if (sequence == null || sequence.ReturnBeat != beat) continue;
                playingReturn = sequence;
                sequence.Play(OnReturnFinished);
                return;
            }
        }

        private void OnReturnFinished(ReturnSequence sequence)
        {
            playingReturn = null;
            if (timeline.CurrentBeat == sequence.ReturnBeat) timeline.AdvanceTo(sequence.NextBeat);
        }

        private IEnumerator RequestSmsAfterDelay()
        {
            yield return new WaitForSeconds(smsDelay);
            smsRoutine = null;
            if (timeline.CurrentBeat != StoryBeat.A1_Elevator) yield break;
            smsRequested = true;
            dialogueRequested.Raise(ElevatorSms);
        }

        private void OnChoreCompleted(ChoreInteractable chore)
        {
            dialogueRequested.Raise(chore.ConversationId);
        }

        private void OnDialogueFinished(string id)
        {
            StoryBeat beat = timeline.CurrentBeat;
            if (id == ElevatorSms && beat == StoryBeat.A1_Elevator)
            {
                timeline.AdvanceTo(StoryBeat.A1_Coworker);
            }
            else if (id == CoworkerTalk && beat == StoryBeat.A1_Coworker)
            {
                timeline.AdvanceTo(StoryBeat.A1_Chores);
            }
            else if (beat == StoryBeat.A1_Chores && IsChoreConversation(id) && AllChoresDone())
            {
                if (act1Exit != null) act1Exit.Begin(EnterAct2);
                else EnterAct2();
            }
        }

        private void EnterAct2()
        {
            if (timeline.CurrentBeat != StoryBeat.A1_Chores) return;
            timeline.AdvanceTo(StoryBeat.A2_C1_Ready);
            dialogueRequested.Raise(Cassette1Appears);
        }

        private bool IsChoreConversation(string id)
        {
            foreach (ChoreInteractable chore in chores) if (chore != null && chore.ConversationId == id) return true;
            return false;
        }

        private bool AllChoresDone() => System.Array.TrueForAll(chores, chore => chore == null || chore.IsDone);
    }
}
