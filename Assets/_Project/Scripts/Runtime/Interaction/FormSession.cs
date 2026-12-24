using System;
using System.Collections.Generic;
using LotoSim.Core;
using UnityEngine;

namespace LotoSim.Interaction
{
    /// <summary>
    /// Formulario abierto. En modo guiado un dato equivocado se explica y hay que corregirlo;
    /// en evaluación se acepta como quedó y el error va al reporte.
    /// </summary>
    public static class FormSession
    {
        private static readonly Dictionary<string, string> _answers = new();
        private static int[] _marks;

        public static FormDefinition Current { get; private set; }
        public static int FieldIndex { get; private set; }
        public static bool IsOpen => Current != null;
        public static FormField Field => IsOpen ? Current.Fields[FieldIndex] : null;

        public static event Action Changed;

        public static bool IsMarked(int option) => IsOpen && (_marks[FieldIndex] & (1 << option)) != 0;

        /// <summary>Lo que se respondió en un formulario ya terminado; null si no se completó.</summary>
        public static string Answer(string key) => _answers.TryGetValue(key, out var answer) ? answer : null;

        public static void Open(FormDefinition form)
        {
            Current = form;
            FieldIndex = 0;
            _marks = new int[form.Fields.Count];
            Changed?.Invoke();
        }

        /// <summary>Con opción única, elegir ya pasa a la página siguiente.</summary>
        public static void Choose(int option)
        {
            if (!IsOpen || option < 0 || option >= Field.Options.Count)
                return;
            if (Field.IsMultiple)
            {
                _marks[FieldIndex] ^= 1 << option;
                Changed?.Invoke();
                return;
            }
            _marks[FieldIndex] = 1 << option;
            Next();
        }

        /// <summary>Confirma una página de opciones múltiples.</summary>
        public static void Confirm()
        {
            if (IsOpen && Field.IsMultiple && _marks[FieldIndex] != 0)
                Next();
        }

        public static void Close()
        {
            if (!IsOpen)
                return;
            Current = null;
            Changed?.Invoke();
        }

        /// <summary>Olvida las respuestas (nueva sesión).</summary>
        public static void Clear()
        {
            _answers.Clear();
            Close();
        }

        private static void Next()
        {
            if (FieldIndex + 1 < Current.Fields.Count)
            {
                FieldIndex++;
                Changed?.Invoke();
                return;
            }
            Submit();
        }

        private static void Submit()
        {
            int wrong = FirstWrongField();
            if (wrong >= 0)
            {
                var correction = Current.Fields[wrong].Correction;
                Signals.Emit(Current.WrongSignal);
                if (SessionContext.IsGuided)
                {
                    Toasts.Show(correction, ToastKind.Warning);
                    FieldIndex = wrong;
                    _marks[wrong] = 0;
                    Changed?.Invoke();
                    return;
                }
            }

            var form = Current;
            for (int i = 0; i < form.Fields.Count; i++)
                _answers[form.Fields[i].Key] = MarkedText(form.Fields[i], _marks[i]);
            Close();
            Signals.RaiseFlag(form.DoneFlag);
            Toasts.Show(form.DoneMessage, ToastKind.Success);
        }

        private static int FirstWrongField()
        {
            for (int i = 0; i < Current.Fields.Count; i++)
            {
                if (!Current.Fields[i].IsCorrect(_marks[i]))
                    return i;
            }
            return -1;
        }

        private static string MarkedText(FormField field, int marks)
        {
            var texts = new List<string>();
            for (int i = 0; i < field.Options.Count; i++)
            {
                if ((marks & (1 << i)) != 0)
                    texts.Add(field.Options[i]);
            }
            return string.Join(", ", texts);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            _answers.Clear();
            Current = null;
            Changed = null;
        }
    }
}
