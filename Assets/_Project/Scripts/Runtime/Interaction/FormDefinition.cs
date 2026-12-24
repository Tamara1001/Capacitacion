using System;
using System.Collections.Generic;
using UnityEngine;

namespace LotoSim.Interaction
{
    /// <summary>Documento que completa la persona: permiso de trabajo o etiqueta. Una pregunta por página.</summary>
    [CreateAssetMenu(menuName = "LotoSim/Form", fileName = "FORM_New")]
    public sealed class FormDefinition : ScriptableObject
    {
        [SerializeField]
        private string _title;

        [SerializeField, Tooltip("Flag que se levanta al terminar")]
        private string _doneFlag;

        [SerializeField, Tooltip("Señal que se emite si se confirma con un dato equivocado")]
        private string _wrongSignal;

        [SerializeField]
        private string _doneMessage;

        [SerializeField]
        private List<FormField> _fields = new();

        public string Title => _title;
        public string DoneFlag => _doneFlag;
        public string WrongSignal => _wrongSignal;
        public string DoneMessage => _doneMessage;
        public IReadOnlyList<FormField> Fields => _fields;

#if UNITY_EDITOR
        public void EditorInitialize(string title, string doneFlag, string wrongSignal, string doneMessage, List<FormField> fields)
        {
            _title = title;
            _doneFlag = doneFlag;
            _wrongSignal = wrongSignal;
            _doneMessage = doneMessage;
            _fields = fields;
        }
#endif
    }

    [Serializable]
    public sealed class FormField
    {
        [SerializeField, Tooltip("Clave para consultar la respuesta, ej. tag.equipment")]
        private string _key;

        [SerializeField, TextArea(1, 6)]
        private string _question;

        [SerializeField, Tooltip("Se pueden marcar varias opciones y hay que confirmar")]
        private bool _isMultiple;

        [SerializeField]
        private List<string> _options = new();

        [SerializeField, Tooltip("Índices de las opciones correctas")]
        private List<int> _correct = new();

        [SerializeField, TextArea(1, 3), Tooltip("Qué se explica en modo guiado si está mal")]
        private string _correction;

        public FormField(string key, string question, bool isMultiple, List<string> options, List<int> correct, string correction)
        {
            _key = key;
            _question = question;
            _isMultiple = isMultiple;
            _options = options;
            _correct = correct;
            _correction = correction;
        }

        public string Key => _key;
        public string Question => _question;
        public bool IsMultiple => _isMultiple;
        public IReadOnlyList<string> Options => _options;
        public string Correction => _correction;

        /// <param name="marks">Un bit por opción marcada.</param>
        public bool IsCorrect(int marks)
        {
            int expected = 0;
            foreach (int index in _correct)
                expected |= 1 << index;
            return marks == expected;
        }
    }
}
