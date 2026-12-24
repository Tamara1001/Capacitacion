using LotoSim.Core;
using LotoSim.Interaction;
using UnityEngine;

namespace LotoSim.Devices
{
    /// <summary>Sello de repuesto sobre la mesa. Hay dos y sólo uno es el de la orden de trabajo.</summary>
    [DisallowMultipleComponent]
    public sealed class SealPart : MonoBehaviour, IHoldInteractable
    {
        public const string WrongSignal = "seal.wrong";

        [SerializeField, Tooltip("Código grabado en la pieza")]
        private string _code;

        [SerializeField]
        private bool _isCorrect;

        private static bool IsNeeded => Signals.HasFlag(PumpCasing.OpenFlag) && !Signals.HasFlag(PumpCasing.ReplacedFlag);

        public bool CanInteract(IInteractor interactor) => IsNeeded;

        public string GetPrompt(IInteractor interactor) =>
            IsNeeded ? $"Colocar el sello {_code}" : $"Sello mecánico {_code}";

        public bool TryGetHold(IInteractor interactor, out HoldAction hold)
        {
            hold = IsNeeded ? new HoldAction(GetPrompt(interactor), 1f, false) : default;
            return IsNeeded;
        }

        public void InteractHold(IInteractor interactor) => Interact(interactor);

        public void Interact(IInteractor interactor)
        {
            if (!IsNeeded || !WorkGate.TryAuthorize("S6.replace"))
                return;
            if (!_isCorrect)
            {
                Signals.Emit(WrongSignal);
                Toasts.Show("La pieza no calza.", ToastKind.Warning);
                return;
            }
            Signals.RaiseFlag(PumpCasing.ReplacedFlag);
            Toasts.Show("Sello nuevo colocado.", ToastKind.Success);
            gameObject.SetActive(false);
        }
    }
}
