using System;
using System.Collections.Generic;
using LotoSim.Core;
using UnityEngine;

namespace LotoSim.Interaction
{
    /// <summary>
    /// Abre un diálogo según el paso del procedimiento en curso (operador, radio, orden de trabajo).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DialogueSource : MonoBehaviour, IInteractable
    {
        [SerializeField]
        private string _prompt = "Hablar con el operador";

        [SerializeField, Tooltip("Diálogos específicos por id de paso (S2) o de tarea (S8.close)")]
        private List<StepDialogue> _stepDialogues = new();

        [SerializeField, Tooltip("Diálogo cuando ningún paso coincide")]
        private DialogueDefinition _fallback;

        /// <summary>Si el paso o la tarea con ese id está en curso. Lo provee el procedimiento; evita que Interaction dependa de Procedure.</summary>
        public static Func<string, bool> IsCurrentProvider { get; set; }

        public bool CanInteract(IInteractor interactor) => Resolve() != null;

        public string GetPrompt(IInteractor interactor) => _prompt;

        public void Interact(IInteractor interactor)
        {
            var dialogue = Resolve();
            if (dialogue != null)
                DialogueSession.Open(dialogue);
        }

        private DialogueDefinition Resolve()
        {
            foreach (var entry in _stepDialogues)
            {
                if (entry.Dialogue != null && !Signals.HasFlag(entry.UntilFlag) &&
                    IsCurrentProvider != null && IsCurrentProvider(entry.StepId))
                    return entry.Dialogue;
            }
            return _fallback;
        }
    }

    [Serializable]
    public sealed class StepDialogue
    {
        [SerializeField]
        private string _stepId;

        [SerializeField]
        private DialogueDefinition _dialogue;

        [SerializeField, Tooltip("Deja de usarse cuando este flag ya está (opcional)")]
        private string _untilFlag;

        public string StepId => _stepId;
        public string UntilFlag => _untilFlag;
        public DialogueDefinition Dialogue => _dialogue;
    }
}
