using LotoSim.Core;
using LotoSim.Interaction;
using UnityEngine;

namespace LotoSim.Devices
{
    /// <summary>
    /// Carcasa de la bomba: abrir y cerrar durante el cambio de sello, y mirar el sello nuevo después.
    /// Entre abrir y cerrar se coloca una <see cref="SealPart"/>. Cada acción pide habilitación.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PumpCasing : MonoBehaviour, IHoldInteractable
    {
        public const string OpenFlag = "seal.open";
        public const string ReplacedFlag = "seal.replaced";
        public const string MaintenanceDoneFlag = "maintenance.done";
        public const string SealCheckedFlag = "seal.checked";
        public const string RunSealFlag = "run.seal";

        private const float WorkSeconds = 1.2f;

        [SerializeField, Tooltip("Pieza que se separa al abrir (opcional)")]
        private Transform _cover;

        [SerializeField, Tooltip("Desplazamiento local de la pieza al abrir")]
        private Vector3 _openOffset = new(-0.12f, 0f, 0f);

        [SerializeField, Tooltip("Objetos que aparecen al terminar el mantenimiento")]
        private GameObject[] _spawnOnDone;

        private enum Stage
        {
            Closed,
            WaitingForSeal,
            ReadyToClose,
            Done
        }

        private static Stage Current =>
            Signals.HasFlag(MaintenanceDoneFlag) ? Stage.Done :
            Signals.HasFlag(ReplacedFlag) ? Stage.ReadyToClose :
            Signals.HasFlag(OpenFlag) ? Stage.WaitingForSeal : Stage.Closed;

        public bool CanInteract(IInteractor interactor) => Current != Stage.WaitingForSeal;

        public string GetPrompt(IInteractor interactor) => Current switch
        {
            Stage.Closed => "Aflojar los pernos y abrir la carcasa",
            Stage.WaitingForSeal => "Carcasa abierta: falta colocar el sello nuevo",
            Stage.ReadyToClose => "Cerrar la carcasa, ajustar en cruz y girar el eje a mano",
            _ => "Mirar el sello nuevo"
        };

        public bool TryGetHold(IInteractor interactor, out HoldAction hold)
        {
            bool works = Current is Stage.Closed or Stage.ReadyToClose;
            hold = works ? new HoldAction(GetPrompt(interactor), WorkSeconds, false) : default;
            return works;
        }

        public void InteractHold(IInteractor interactor) => Interact(interactor);

        public void Interact(IInteractor interactor)
        {
            switch (Current)
            {
                case Stage.Closed:
                    if (!WorkGate.TryAuthorize("S6.open"))
                        return;
                    MoveCover(true);
                    Signals.RaiseFlag(OpenFlag);
                    Toasts.Show("Carcasa abierta.", ToastKind.Success);
                    break;
                case Stage.ReadyToClose:
                    if (!WorkGate.TryAuthorize("S6.close"))
                        return;
                    MoveCover(false);
                    foreach (var spawned in _spawnOnDone)
                    {
                        if (spawned != null)
                            spawned.SetActive(true);
                    }
                    Signals.RaiseFlag(MaintenanceDoneFlag);
                    Toasts.Show("Sello cambiado: el eje gira libre.", ToastKind.Success);
                    break;
                case Stage.Done:
                    LookAtSeal();
                    break;
            }
        }

        private static void LookAtSeal()
        {
            var pump = Services.Get<PumpSystem>();
            if (pump == null)
                return;
            if (pump.IsRunning)
            {
                Signals.RaiseFlag(RunSealFlag);
                Toasts.Show("El sello no gotea con la bomba en marcha.", ToastKind.Success);
            }
            else if (!pump.IsDepressurized)
            {
                Signals.RaiseFlag(SealCheckedFlag);
                Toasts.Show("El sello nuevo no gotea.", ToastKind.Success);
            }
            else
            {
                Toasts.Show("El sello está seco: la bomba todavía no tiene agua.");
            }
        }

        private void MoveCover(bool open)
        {
            if (_cover != null)
                _cover.localPosition += open ? _openOffset : -_openOffset;
        }
    }
}
