using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C4
{
    /// <summary>
    /// K4 oyuncusunun çimde adım sesi: yere basarken yürünen yol stepLength'i her geçtiğinde
    /// EVT_PlaySfx'e adım ipucunu (CUE_C4_Footstep) yollar. Yakalanınca susar.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class C4Footsteps : MonoBehaviour
    {
        [SerializeField] private C4PlayerController player;
        [SerializeField] private AudioCueSO footstep;
        [SerializeField] private AudioCueEventSO playSfx;
        [Tooltip("İki adım arası yol (m).")]
        [SerializeField] private float stepLength = 0.8f;
        [Tooltip("Bundan uzun sıçrama (yeniden başlatma) adım sayılmaz.")]
        [SerializeField] private float teleportDistance = 2f;

        private CharacterController controller;
        private Vector3 last;
        private float travelled;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (player == null) Debug.LogError($"{name}: player atanmamış", this);
            if (footstep == null) Debug.LogError($"{name}: footstep (CUE_C4_Footstep) atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: playSfx (EVT_PlaySfx) atanmamış", this);
            last = transform.position;
        }

        private void FixedUpdate()
        {
            Vector3 moved = transform.position - last;
            moved.y = 0f;
            last = transform.position;
            if (player == null || player.IsCaught || !controller.isGrounded) return;

            float step = moved.magnitude;
            if (step > teleportDistance) return;

            travelled += step;
            if (travelled < stepLength) return;
            travelled -= stepLength;
            if (footstep != null && playSfx != null) playSfx.Raise(footstep);
        }
    }
}
