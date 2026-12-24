using System;
using LotoSim.Core;
using UnityEngine;

namespace LotoSim.Interaction
{
    /// <summary>Cadena que delimita la zona de trabajo. Se retira recién con la bomba entregada en marcha.</summary>
    [DisallowMultipleComponent]
    public sealed class ZoneChain : MonoBehaviour, IInteractable
    {
        public const string PlacedFlag = "zone.placed";
        public const string RemovedFlag = "zone.removed";

        [SerializeField, Tooltip("Cadena tendida alrededor de la bomba")]
        private GameObject _placedVisual;

        [SerializeField, Tooltip("Cadena guardada en su soporte")]
        private GameObject _storedVisual;

        /// <summary>Lo provee el procedimiento: si ya se puede levantar la zona.</summary>
        public static Func<bool> CanRemoveProvider { get; set; }

        private static bool IsPlaced => Signals.HasFlag(PlacedFlag) && !Signals.HasFlag(RemovedFlag);

        private void Awake() => Refresh();

        public bool CanInteract(IInteractor interactor) =>
            !Signals.HasFlag(PlacedFlag) || (IsPlaced && CanRemoveProvider != null && CanRemoveProvider());

        public string GetPrompt(IInteractor interactor)
        {
            if (!Signals.HasFlag(PlacedFlag))
                return "Delimitar la zona con la cadena";
            if (!IsPlaced)
                return "Cadena guardada";
            return CanInteract(interactor) ? "Retirar la cadena" : "La zona sigue delimitada";
        }

        public void Interact(IInteractor interactor)
        {
            if (!CanInteract(interactor))
                return;
            bool placing = !Signals.HasFlag(PlacedFlag);
            Signals.RaiseFlag(placing ? PlacedFlag : RemovedFlag);
            Refresh();
            Toasts.Show(placing ? "Zona delimitada." : "Cadena retirada.", ToastKind.Success);
        }

        private void Refresh()
        {
            if (_placedVisual != null) _placedVisual.SetActive(IsPlaced);
            if (_storedVisual != null) _storedVisual.SetActive(!IsPlaced);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => CanRemoveProvider = null;
    }
}
