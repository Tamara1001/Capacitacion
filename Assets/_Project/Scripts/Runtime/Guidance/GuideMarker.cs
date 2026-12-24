using TMPro;
using UnityEngine;

namespace LotoSim.Guidance
{
    /// <summary>
    /// Etiqueta flotante de la guía: un punto ámbar que, en el objetivo más cercano a la mirada, se abre con el
    /// texto de la tarea. Vive en el mundo (sirve en VR) y mantiene el mismo tamaño aparente a cualquier distancia.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GuideMarker : MonoBehaviour
    {
        [SerializeField]
        private RectTransform _pill;

        [SerializeField]
        private TMP_Text _text;

        [SerializeField, Tooltip("Escala por metro de distancia a la cámara")]
        private float _scalePerMeter = 0.00135f;

        [SerializeField, Tooltip("Cuánto se acerca a la cámara para no quedar metida en el objeto (m)")]
        private float _towardView = 0.12f;

        private const float Height = 34f;
        private const float TextPadding = 48f;

        private float _expandedWidth = Height;

        public void SetText(string text)
        {
            _text.text = text;
            _expandedWidth = _text.GetPreferredValues(text).x + TextPadding;
        }

        public void Place(Vector3 position, Transform view, bool expanded)
        {
            var toView = view.position - position;
            float distance = toView.magnitude;
            transform.SetPositionAndRotation(
                position + toView / Mathf.Max(distance, 0.01f) * Mathf.Min(_towardView, distance * 0.2f), view.rotation);
            transform.localScale = Vector3.one * (Mathf.Clamp(distance, 0.8f, 7f) * _scalePerMeter);

            _text.enabled = expanded;
            _pill.sizeDelta = new Vector2(expanded ? _expandedWidth : Height, Height);
        }
    }
}
