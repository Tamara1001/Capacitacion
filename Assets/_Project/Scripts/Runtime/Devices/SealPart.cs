using System.Collections;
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

        [SerializeField, Tooltip("Dónde queda en la bomba, sobre el eje (posición local a la caja)")]
        private Vector3 _fittedPosition = new(2.355f, 0.6f, 0.58f);

        [SerializeField, Tooltip("Desde dónde se lo acerca al eje, relativo a su lugar en la bomba")]
        private Vector3 _approach = new(0f, 0.03f, -0.34f);

        private const float FitSeconds = 1.1f;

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
            StartCoroutine(Fit());
        }

        // Sale de la caja en la mano, como cualquier pieza que se recoge, y aparece frente a la bomba para entrar en el eje.
        // Así no cruza la sala volando ni atraviesa el cuerpo de la bomba.
        private IEnumerator Fit()
        {
            foreach (var part in GetComponentsInChildren<Collider>())
                part.enabled = false;
            foreach (Transform child in transform)
            {
                if (child.name.StartsWith("Label_"))
                    child.gameObject.SetActive(false);
            }
            var alongShaft = Quaternion.Euler(0f, 0f, 90f);
            transform.SetLocalPositionAndRotation(_fittedPosition + _approach, alongShaft);
            yield return Tween.MoveLocal(this, transform, _fittedPosition, alongShaft, FitSeconds);
            gameObject.SetActive(false);
        }
    }
}
