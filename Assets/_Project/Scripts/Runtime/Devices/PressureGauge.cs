using LotoSim.Core;
using LotoSim.Interaction;
using UnityEngine;

namespace LotoSim.Devices
{
    /// <summary>Manómetro PI-101: muestra la presión con la aguja y permite "leerlo".</summary>
    [DisallowMultipleComponent]
    public sealed class PressureGauge : MonoBehaviour, IInteractable
    {
        public const string ReadSignal = "gauge.read";
        public const string ReadZeroSignal = "gauge.read.zero";
        /// <summary>Se leyó presión normal de trabajo con la bomba reparada en marcha.</summary>
        public const string RunGaugeFlag = "run.gauge";

        private const float MinWorkingPressure = 3.5f;
        private const float FlutterBar = 0.6f;

        [SerializeField]
        private PumpSystem _pump;

        [SerializeField, Tooltip("Pivot de la aguja; rota sobre su eje Z local")]
        private Transform _needle;

        [SerializeField]
        private float _maxPressure = 10f;

        [SerializeField]
        private float _sweepDegrees = 270f;

        public bool CanInteract(IInteractor interactor) => _pump != null;

        public string GetPrompt(IInteractor interactor) => "Leer el manómetro PI-101";

        public void Interact(IInteractor interactor)
        {
            Signals.Emit(ReadSignal);
            if (_pump.IsDepressurized)
                Signals.Emit(ReadZeroSignal);
            if (_pump.IsRunning && _pump.Pressure >= MinWorkingPressure && Signals.HasFlag(PumpCasing.MaintenanceDoneFlag))
                Signals.RaiseFlag(RunGaugeFlag);
            Toasts.Show($"PI-101 marca {_pump.Pressure:0.0} bar.");
        }

        private void Update()
        {
            if (_pump == null || _needle == null)
                return;
            // Sin succión la bomba cavita: la aguja no se queda quieta.
            float flutter = _pump.IsRunningDry ? (Mathf.PerlinNoise(Time.time * 9f, 0f) - 0.3f) * FlutterBar : 0f;
            float t = Mathf.Clamp01((_pump.Pressure + flutter) / _maxPressure);
            float angle = _sweepDegrees * 0.5f - t * _sweepDegrees;
            _needle.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
