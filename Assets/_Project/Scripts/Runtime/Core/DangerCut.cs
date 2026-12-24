using System;
using UnityEngine;

namespace LotoSim.Core
{
    /// <summary>
    /// Corte a negro cuando el próximo instante sería un accidente: la acción no se aplica y se explica por qué.
    /// Mientras está abierto no se puede mover ni interactuar. En evaluación no da la solución.
    /// </summary>
    public static class DangerCut
    {
        private const string AssessmentText = "Situación peligrosa. La acción se detuvo.";

        public static string Text { get; private set; }
        public static bool IsOpen => Text != null;

        public static event Action Changed;

        public static void Show(string explanation)
        {
            Text = SessionContext.IsGuided ? explanation : AssessmentText;
            Changed?.Invoke();
        }

        public static void Dismiss()
        {
            if (!IsOpen)
                return;
            Text = null;
            Changed?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Text = null;
            Changed = null;
        }
    }
}
