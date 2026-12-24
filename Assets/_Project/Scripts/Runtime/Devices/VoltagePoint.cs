using LotoSim.Interaction;
using UnityEngine;

namespace LotoSim.Devices
{
    /// <summary>Lugar donde se apoya el detector: la fuente de prueba o los bornes de salida de DS-101.</summary>
    [DisallowMultipleComponent]
    public sealed class VoltagePoint : MonoBehaviour, IHoldInteractable
    {
        [SerializeField]
        private VoltageTester _tester;

        [SerializeField, Tooltip("Es la fuente de prueba; si no, son los bornes a medir")]
        private bool _isProvingSource;

        public bool CanInteract(IInteractor interactor) => interactor.Kit != null && interactor.Kit.IsCollected;

        public string GetPrompt(IInteractor interactor)
        {
            if (!CanInteract(interactor))
                return "Necesitás el detector de tensión del kit LOTO";
            return _isProvingSource
                ? "Probar el detector en la fuente de prueba"
                : "Medir la tensión en los bornes de salida de DS-101";
        }

        public bool TryGetHold(IInteractor interactor, out HoldAction hold)
        {
            bool canUse = CanInteract(interactor);
            hold = canUse ? new HoldAction(GetPrompt(interactor), _isProvingSource ? 0.5f : 1f, false) : default;
            return canUse;
        }

        public void InteractHold(IInteractor interactor) => Interact(interactor);

        public void Interact(IInteractor interactor)
        {
            if (!CanInteract(interactor))
                return;
            if (_isProvingSource)
                _tester.Prove();
            else
                _tester.Measure();
        }
    }
}
