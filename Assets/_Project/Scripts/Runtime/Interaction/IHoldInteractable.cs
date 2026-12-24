namespace LotoSim.Interaction
{
    /// <summary>
    /// Objeto con una acción que pide mantener apretado (mover una palanca, sacar un candado).
    /// En VR el mismo gesto es agarrar y sostener.
    /// </summary>
    public interface IHoldInteractable : IInteractable
    {
        /// <summary>
        /// Acción sostenida disponible ahora. Si devuelve true, el click corto sigue haciendo
        /// <see cref="IInteractable.Interact"/> sólo cuando <paramref name="hold"/>.TapAlsoActs es true.
        /// </summary>
        bool TryGetHold(IInteractor interactor, out HoldAction hold);

        void InteractHold(IInteractor interactor);
    }

    public readonly struct HoldAction
    {
        public readonly string Prompt;
        public readonly float Seconds;
        public readonly bool TapAlsoActs;

        public HoldAction(string prompt, float seconds, bool tapAlsoActs)
        {
            Prompt = prompt;
            Seconds = seconds;
            TapAlsoActs = tapAlsoActs;
        }
    }
}
