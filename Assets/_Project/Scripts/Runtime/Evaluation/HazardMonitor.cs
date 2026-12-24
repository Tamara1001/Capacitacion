using LotoSim.Core;
using LotoSim.Devices;
using LotoSim.Interaction;
using UnityEngine;

namespace LotoSim.Evaluation
{
    /// <summary>
    /// Reglas de peligro y de orden específicas de la P-101. Corre en los handlers de eventos,
    /// antes de que la bomba recalcule (LateUpdate): ve el estado previo a la acción.
    /// Los errores que nacen de una señal puntual (trabajo no habilitado, sello equivocado…) están en el catálogo.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HazardMonitor : MonoBehaviour
    {
        private const string Disconnect = "DS-101";
        private const string Suction = "V-101";
        private const string Discharge = "V-102";
        private const string Bleed = "V-103";

        private const string NotifyRestore = "notify.restore";
        private const string PermitSigned = "permit.signed";

        private static readonly string[] LeftBehind = { "tool.wrench", "tool.screwdriver", "tool.old-seal" };

        [SerializeField]
        private AssessmentTracker _tracker;

        [SerializeField]
        private PumpSystem _pump;

        [SerializeField, Tooltip("Segundos aceptables en marcha con la descarga cerrada, al parar o al arrancar")]
        private float _deadheadTolerance = 30f;

        private bool _wasLeaking;
        private bool _wasRunningDry;
        private float _deadheadSeconds;
        private bool _deadheadReported;

        public float DeadheadTolerance => _deadheadTolerance;

        private static bool IsWorkDone => Signals.HasFlag(PumpCasing.MaintenanceDoneFlag);

        private void OnEnable()
        {
            SimEvents.Subscribe<DeviceStateChanged>(OnDeviceStateChanged);
            SimEvents.Subscribe<SocketChanged>(OnSocketChanged);
            SimEvents.Subscribe<PumpStateChanged>(OnPumpStateChanged);
            SimEvents.Subscribe<ActionSignal>(OnActionSignal);
        }

        private void OnDisable()
        {
            SimEvents.Unsubscribe<DeviceStateChanged>(OnDeviceStateChanged);
            SimEvents.Unsubscribe<SocketChanged>(OnSocketChanged);
            SimEvents.Unsubscribe<PumpStateChanged>(OnPumpStateChanged);
            SimEvents.Unsubscribe<ActionSignal>(OnActionSignal);
        }

        private void Update()
        {
            if (_pump.IsRunningDry && !_wasRunningDry)
                _tracker.Report(MistakeIds.SuctionClosedRunning);
            _wasRunningDry = _pump.IsRunningDry;

            if (!_pump.IsDeadheaded)
            {
                _deadheadSeconds = 0f;
                _deadheadReported = false;
                return;
            }
            _deadheadSeconds += Time.deltaTime;
            if (_deadheadReported || _deadheadSeconds < _deadheadTolerance)
                return;
            _deadheadReported = true;
            _tracker.Report(MistakeIds.Deadhead);
        }

        private void OnDeviceStateChanged(DeviceStateChanged evt)
        {
            // Retirar el protector ya se controló como intento de trabajo.
            if (evt.DeviceId == CouplingGuard.Id && evt.State == DeviceState.Open)
                return;
            CheckPermit();
            CheckPpe(HandsFor(evt.DeviceId));

            switch (evt.DeviceId)
            {
                case Disconnect when evt.State == DeviceState.Off && _pump.IsRunning:
                    _tracker.Report(MistakeIds.SwitchUnderLoad);
                    break;
                case Disconnect when evt.State == DeviceState.On && IsWorkDone:
                    CheckLeftBehind();
                    CheckBleedClosed();
                    break;
                case Suction when evt.State == DeviceState.Closed && !_pump.IsRunning && IsState(Discharge, DeviceState.Open):
                    _tracker.Report(MistakeIds.ValveCloseOrder);
                    break;
                case Suction or Discharge when evt.State == DeviceState.Open && IsWorkDone:
                    if (evt.DeviceId == Discharge && IsState(Suction, DeviceState.Closed))
                        _tracker.Report(MistakeIds.RestoreValveOrder);
                    CheckBleedClosed();
                    break;
            }
        }

        private void OnSocketChanged(SocketChanged evt)
        {
            if (evt.Placed)
                CheckPermit();
            CheckPpe(HandsFor(evt.DeviceId));
            var socket = DeviceRegistry.Get(evt.DeviceId)?.Socket;

            if (evt.Placed)
            {
                if (evt.Item == LotoItemType.Tag && socket != null && !socket.Has(LotoItemType.Padlock))
                    _tracker.Report(MistakeIds.TagWithoutLock);
                return;
            }

            if (!IsWorkDone)
            {
                if (evt.Item is LotoItemType.Padlock or LotoItemType.ValveLockout)
                    _tracker.Report(MistakeIds.LockRemovedEarly);
            }
            else if (!Signals.HasFlag(NotifyRestore))
            {
                _tracker.Report(MistakeIds.RestoreNoNotify);
            }
        }

        private void OnPumpStateChanged(PumpStateChanged evt)
        {
            // Sólo al empezar la fuga: el evento se repite con cualquier otro cambio de la bomba.
            if (evt.IsLeaking && !_wasLeaking)
            {
                _tracker.Report(IsWorkDone ? MistakeIds.RestoreBleedOpen : MistakeIds.PressurizedBleed);
                Toasts.Show("¡Sale agua por la purga!", ToastKind.Error);
            }
            _wasLeaking = evt.IsLeaking;
        }

        private void OnActionSignal(ActionSignal evt)
        {
            switch (evt.Key)
            {
                case WorkGate.AttemptSignal:
                    CheckPpe(HandPpe.Mechanical);
                    break;
                case VoltageTester.MeasureSignal:
                    CheckPpe(HandPpe.Electrical);
                    break;
                case ControlStation.StartSignal:
                    CheckPpe(HandPpe.None);
                    break;
                case ControlStation.StopSignal:
                    // Parar la bomba nunca se castiga por falta de casco: puede ser una emergencia.
                    CheckHearing();
                    break;
            }
        }

        private void CheckPermit()
        {
            if (!Signals.HasFlag(PermitSigned))
                _tracker.Report(MistakeIds.PermitMissing);
        }

        /// <summary>
        /// A lo sumo un error de EPP por acción, el más grave que todavía no se haya registrado.
        /// </summary>
        /// <param name="hands">Guantes que pide la acción; None si no importa cuáles.</param>
        private void CheckPpe(HandPpe hands)
        {
            if (!(Signals.HasFlag("ppe.helmet") && Signals.HasFlag("ppe.glasses")) && ReportOnce(MistakeIds.PpeMissing))
                return;
            var protection = Services.Get<HandProtection>();
            bool wrongHands = hands != HandPpe.None && (protection == null || protection.Worn != hands);
            if (wrongHands && ReportOnce(hands == HandPpe.Electrical ? MistakeIds.PpeElectrical : MistakeIds.PpeMechanical))
                return;
            CheckHearing();
        }

        private void CheckHearing()
        {
            if (_pump.IsRunning && !Signals.HasFlag("ppe.hearing"))
                ReportOnce(MistakeIds.PpeHearing);
        }

        private bool ReportOnce(string mistakeId)
        {
            if (_tracker.HasReported(mistakeId))
                return false;
            _tracker.Report(mistakeId);
            return true;
        }

        private void CheckLeftBehind()
        {
            foreach (var flag in LeftBehind)
            {
                if (Signals.HasFlag(flag))
                    continue;
                _tracker.Report(MistakeIds.RestoreTools);
                return;
            }
        }

        private void CheckBleedClosed()
        {
            if (IsState(Bleed, DeviceState.Open))
                _tracker.Report(MistakeIds.RestoreBleedOpen);
        }

        private static HandPpe HandsFor(string deviceId) =>
            deviceId == Disconnect ? HandPpe.Electrical : HandPpe.Mechanical;

        private static bool IsState(string deviceId, DeviceState state)
        {
            var device = DeviceRegistry.Get(deviceId);
            return device != null && device.State == state;
        }
    }
}
