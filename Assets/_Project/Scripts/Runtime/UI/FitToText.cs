using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LotoSim.UI
{
    /// <summary>Ajusta el fondo al texto que contiene y lo oculta cuando no hay texto.</summary>
    [RequireComponent(typeof(Image))]
    [DisallowMultipleComponent]
    public sealed class FitToText : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _text;

        [SerializeField]
        private Vector2 _padding = new(36f, 18f);

        private Image _image;
        private string _last;

        private void Awake() => _image = GetComponent<Image>();

        private void LateUpdate()
        {
            _image.enabled = _text.isActiveAndEnabled && !string.IsNullOrEmpty(_text.text);
            if (!_image.enabled || _last == _text.text)
                return;
            _last = _text.text;
            ((RectTransform)transform).sizeDelta = _text.GetPreferredValues(_last, 2000f, 2000f) + _padding;
        }
    }
}
