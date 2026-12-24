using LotoSim.Core;
using TMPro;
using UnityEngine;

namespace LotoSim.UI
{
    /// <summary>Pantalla del corte a negro: qué estabas por hacer, qué podía pasar y qué hacer en su lugar.</summary>
    [DisallowMultipleComponent]
    public sealed class DangerCutView : MonoBehaviour
    {
        [SerializeField, Tooltip("Tapa toda la pantalla; se funde con su CanvasGroup")]
        private CanvasGroup _panel;

        [SerializeField]
        private TMP_Text _text;

        [SerializeField]
        private float _fadeSeconds = 0.2f;

        private void Awake()
        {
            _panel.alpha = 0f;
            _panel.gameObject.SetActive(false);
        }

        private void OnEnable() => DangerCut.Changed += Refresh;

        private void OnDisable() => DangerCut.Changed -= Refresh;

        private void Update()
        {
            if (_panel.gameObject.activeSelf)
                _panel.alpha = Mathf.MoveTowards(_panel.alpha, 1f, Time.unscaledDeltaTime / _fadeSeconds);
        }

        private void Refresh()
        {
            _panel.gameObject.SetActive(DangerCut.IsOpen);
            _panel.alpha = 0f;
            if (DangerCut.IsOpen)
                _text.text = $"{DangerCut.Text}\n\n<size=70%><color={HudView.GuideColor}>Click para volver a intentar</color></size>";
        }
    }
}
