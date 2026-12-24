using LotoSim.Core;
using LotoSim.Interaction;
using UnityEngine;

namespace LotoSim.Devices
{
    /// <summary>
    /// Salida de la purga V-103. Se mira porque el manómetro solo no alcanza: puede estar trabado o tapado.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BleedOutlet : MonoBehaviour, IInteractable
    {
        [SerializeField]
        private PumpSystem _pump;

        [SerializeField]
        private Valve _bleed;

        public bool CanInteract(IInteractor interactor) => true;

        public string GetPrompt(IInteractor interactor) => "Mirar la salida de la purga";

        public void Interact(IInteractor interactor)
        {
            if (!_bleed.IsOpen)
            {
                Toasts.Show("La purga está cerrada: así no se sabe si queda agua.");
                return;
            }
            if (!_pump.IsDepressurized)
            {
                Toasts.Show("Todavía sale agua por la purga.");
                return;
            }
            Services.Get<IsolationMonitor>()?.Record(IsolationMonitor.BleedDry);
            Toasts.Show("Ya no sale agua por la purga.", ToastKind.Success);
        }
    }
}
