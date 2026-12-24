using LotoSim.Core;
using UnityEngine;

namespace LotoSim.Interaction
{
    /// <summary>Objeto que abre un formulario, ej. la carpeta con la orden y el permiso de trabajo.</summary>
    [DisallowMultipleComponent]
    public sealed class FormSource : MonoBehaviour, IInteractable
    {
        [SerializeField]
        private string _prompt = "Completar";

        [SerializeField]
        private string _donePrompt = "Ya está completo";

        [SerializeField]
        private FormDefinition _form;

        private bool IsDone => _form == null || Signals.HasFlag(_form.DoneFlag);

        public bool CanInteract(IInteractor interactor) => !IsDone;

        public string GetPrompt(IInteractor interactor) => IsDone ? _donePrompt : _prompt;

        public void Interact(IInteractor interactor)
        {
            if (!IsDone)
                FormSession.Open(_form);
        }
    }
}
