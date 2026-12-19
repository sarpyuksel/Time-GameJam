using Jam.Core.State;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Baskı oyununun klavyesi (B-06, Controls_2D_UI → Press haritası): 1–8 mürekkep, Q–I kalıp, Boşluk bas, Enter teslim,
    /// Geri Sil temizle. Kart/teslim aralarında Boşluk ve Enter "devam" demektir. Fare tıkları UI butonlarından gelir.
    /// Hangi mürekkep/kalıp: basılan tuşun action içindeki bağlama sırası. Kilitliyken ve pause'ta hiçbir şey yapmaz.
    /// </summary>
    public sealed class PressInput : MonoBehaviour
    {
        [SerializeField] private PressGame game;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private InputActionReference inkAction;
        [SerializeField] private InputActionReference stencilAction;
        [SerializeField] private InputActionReference stampAction;
        [SerializeField] private InputActionReference deliverAction;
        [SerializeField] private InputActionReference clearAction;

        private bool Blocked => game == null || Time.timeScale <= 0f || (inputLock != null && inputLock.IsLocked);

        private void Awake()
        {
            if (game == null) Debug.LogError($"{name}: PressGame atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: InputLockSO atanmamış", this);
            if (inkAction == null || stencilAction == null || stampAction == null || deliverAction == null || clearAction == null)
                Debug.LogError($"{name}: Press action'larından biri atanmamış (Jam > Kaset 2 kurulumunu çalıştır)", this);
        }

        private void OnEnable()
        {
            Bind(inkAction, OnInk, true);
            Bind(stencilAction, OnStencil, true);
            Bind(stampAction, OnStamp, true);
            Bind(deliverAction, OnDeliver, true);
            Bind(clearAction, OnClear, true);
        }

        private void OnDisable()
        {
            Bind(inkAction, OnInk, false);
            Bind(stencilAction, OnStencil, false);
            Bind(stampAction, OnStamp, false);
            Bind(deliverAction, OnDeliver, false);
            Bind(clearAction, OnClear, false);
        }

        private void OnInk(InputAction.CallbackContext ctx)
        {
            if (!Blocked) game.SelectInk(ctx.action.GetBindingIndexForControl(ctx.control));
        }

        private void OnStencil(InputAction.CallbackContext ctx)
        {
            if (!Blocked) game.SelectStencil(ctx.action.GetBindingIndexForControl(ctx.control));
        }

        private void OnStamp(InputAction.CallbackContext _)
        {
            if (Blocked) return;
            if (game.Phase == PressPhase.Play) game.Stamp();
            else game.Continue();
        }

        private void OnDeliver(InputAction.CallbackContext _)
        {
            if (Blocked) return;
            if (game.Phase == PressPhase.Play) game.Deliver();
            else game.Continue();
        }

        private void OnClear(InputAction.CallbackContext _)
        {
            if (!Blocked) game.Clear();
        }

        private static void Bind(InputActionReference reference, System.Action<InputAction.CallbackContext> handler, bool on)
        {
            if (reference == null || reference.action == null) return;
            if (on)
            {
                reference.action.performed += handler;
                reference.action.Enable();
            }
            else reference.action.performed -= handler;
        }
    }
}
