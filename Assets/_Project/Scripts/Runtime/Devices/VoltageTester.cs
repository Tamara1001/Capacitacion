using LotoSim.Core;
using UnityEngine;

namespace LotoSim.Devices
{
    /// <summary>Detector de tensión del kit. Une los puntos de contacto del tablero con la secuencia de comprobación.</summary>
    [DisallowMultipleComponent]
    public sealed class VoltageTester : MonoBehaviour
    {
        /// <summary>Se apoyó el detector en los bornes (para exigir el EPP eléctrico).</summary>
        public const string MeasureSignal = "tester.measure";
        public const string NotProvenSignal = "tester.not.proven";

        [SerializeField, Tooltip("Seccionador cuya salida se mide")]
        private DisconnectSwitch _disconnect;

        private readonly VoltageCheck _check = new();

        private void OnEnable()
        {
            SimEvents.Subscribe<DeviceStateChanged>(OnDeviceStateChanged);
            SimEvents.Subscribe<SocketChanged>(OnSocketChanged);
        }

        private void OnDisable()
        {
            SimEvents.Unsubscribe<DeviceStateChanged>(OnDeviceStateChanged);
            SimEvents.Unsubscribe<SocketChanged>(OnSocketChanged);
        }

        public void Prove()
        {
            if (_check.Prove() != VoltageReading.Complete)
            {
                Toasts.Show("El detector enciende en la fuente de prueba: funciona.");
                return;
            }
            var isolation = Services.Get<IsolationMonitor>();
            if (isolation != null && isolation.Record(IsolationMonitor.Voltage))
                Toasts.Show("El detector sigue funcionando: ausencia de tensión comprobada.", ToastKind.Success);
            else
                Toasts.Show(SessionContext.IsGuided
                    ? "La medición no vale: DS-101 tiene que estar abierto y con candado."
                    : "El detector sigue funcionando.", ToastKind.Warning);
        }

        public void Measure()
        {
            Signals.Emit(MeasureSignal);
            switch (_check.Measure(_disconnect.State == DeviceState.On))
            {
                case VoltageReading.Live:
                    Toasts.Show("¡Hay tensión! El detector enciende: 380 V.", ToastKind.Error);
                    break;
                case VoltageReading.ZeroUnproven:
                    Toasts.Show("El detector marca 0 V en las seis lecturas.");
                    Signals.Emit(NotProvenSignal);
                    break;
                default:
                    Toasts.Show(SessionContext.IsGuided
                        ? "0 V entre fases y contra tierra. Volvé a probar el detector."
                        : "El detector marca 0 V en las seis lecturas.");
                    break;
            }
        }

        private void OnDeviceStateChanged(DeviceStateChanged evt)
        {
            if (evt.DeviceId == _disconnect.DeviceId)
                _check.DiscardMeasurement();
        }

        private void OnSocketChanged(SocketChanged evt)
        {
            if (evt.DeviceId == _disconnect.DeviceId && !evt.Placed)
                _check.DiscardMeasurement();
        }
    }
}
