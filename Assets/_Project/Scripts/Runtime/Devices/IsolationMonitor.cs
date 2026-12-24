using LotoSim.Core;
using UnityEngine;

namespace LotoSim.Devices
{
    /// <summary>Qué energía sigue sin controlar, de la más a la menos inmediata.</summary>
    public enum EnergyHazard
    {
        None = 0,
        Pressure = 1,
        Electrical = 2,
        Valves = 3,
        Unverified = 4
    }

    /// <summary>
    /// Estado real del aislamiento de la P-101: si cada punto está bloqueado ahora y qué comprobaciones
    /// siguen valiendo. Mover un punto o sacar un candado invalida sólo lo que dependía de ese punto.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IsolationMonitor : MonoBehaviour
    {
        public const string Tryout = "tryout";
        public const string TryoutReset = "tryout.reset";
        public const string Voltage = "voltage.DS-101";
        public const string PressureZero = "pressure.zero";
        public const string BleedDry = "bleed.dry";
        public const string Register = "register";

        private const string Disconnect = "DS-101";
        private const string Suction = "V-101";
        private const string Discharge = "V-102";
        private const string Bleed = "V-103";

        [SerializeField]
        private PumpSystem _pump;

        private readonly CheckBook _checks = new();

        public static string Lever(string deviceId) => $"lever.{deviceId}";

        /// <summary>Todos los puntos en posición segura, con candado (y bloqueo de válvula si corresponde).</summary>
        public bool IsLockedOut => IsPointLocked(Disconnect) && AreValvesLocked;

        /// <summary>Se puede intervenir: bloqueado, sin presión y verificado.</summary>
        public bool IsVerified => Hazard == EnergyHazard.None;

        /// <summary>La energía más peligrosa que falta controlar para poder tocar el equipo.</summary>
        public EnergyHazard Hazard
        {
            get
            {
                if (!_pump.IsDepressurized)
                    return EnergyHazard.Pressure;
                if (!IsPointLocked(Disconnect))
                    return EnergyHazard.Electrical;
                if (!AreValvesLocked)
                    return EnergyHazard.Valves;
                bool verified = _checks.IsValid(Tryout) && _checks.IsValid(Voltage) &&
                                _checks.IsValid(PressureZero) && _checks.IsValid(BleedDry);
                return verified ? EnergyHazard.None : EnergyHazard.Unverified;
            }
        }

        private static bool AreValvesLocked => IsPointLocked(Suction) && IsPointLocked(Discharge);

        private bool IsDrained => AreValvesLocked && _pump.IsDepressurized;

        private void Awake()
        {
            Services.Register(this);
            foreach (var id in new[] { Disconnect, Suction, Discharge })
                _checks.Define(Lever(id), () => IsPointLocked(id));
            _checks.Define(Tryout, () => IsPointLocked(Disconnect));
            _checks.Define(TryoutReset, () => _checks.IsValid(Tryout));
            _checks.Define(Voltage, () => IsPointLocked(Disconnect));
            _checks.Define(PressureZero, () => IsDrained);
            _checks.Define(BleedDry, () => IsDrained && IsOpen(Bleed));
            _checks.Define(Register, () => IsVerified);
        }

        private void OnDestroy() => Services.Unregister(this);

        private void OnEnable()
        {
            SimEvents.Subscribe<ActionSignal>(OnActionSignal);
            SimEvents.Subscribe<DeviceStateChanged>(OnDeviceStateChanged);
            SimEvents.Subscribe<SocketChanged>(OnSocketChanged);
            SimEvents.Subscribe<PumpStateChanged>(OnPumpStateChanged);
        }

        private void OnDisable()
        {
            SimEvents.Unsubscribe<ActionSignal>(OnActionSignal);
            SimEvents.Unsubscribe<DeviceStateChanged>(OnDeviceStateChanged);
            SimEvents.Unsubscribe<SocketChanged>(OnSocketChanged);
            SimEvents.Unsubscribe<PumpStateChanged>(OnPumpStateChanged);
        }

        public bool IsValid(string check) => _checks.IsValid(check);

        /// <summary>Registra una comprobación hecha por el usuario. Devuelve false si todavía no vale.</summary>
        public bool Record(string check)
        {
            if (!_checks.Record(check))
                return false;
            SimEvents.Publish(new ChecksChanged());
            return true;
        }

        public static bool IsPointLocked(string deviceId)
        {
            var device = DeviceRegistry.Get(deviceId);
            if (device == null || device.Socket == null || !device.IsIsolated)
                return false;
            var socket = device.Socket;
            return socket.Has(LotoItemType.Padlock) &&
                   (!socket.RequiresLockout || socket.Has(LotoItemType.ValveLockout));
        }

        private static bool IsOpen(string deviceId)
        {
            var device = DeviceRegistry.Get(deviceId);
            return device != null && device.State == DeviceState.Open;
        }

        private void OnActionSignal(ActionSignal evt)
        {
            switch (evt.Key)
            {
                case ControlStation.StartRefusedSignal: Record(Tryout); break;
                case ControlStation.StopSignal: Record(TryoutReset); break;
                case PressureGauge.ReadZeroSignal: Record(PressureZero); break;
            }
        }

        private void OnDeviceStateChanged(DeviceStateChanged evt) => Revalidate();

        private void OnSocketChanged(SocketChanged evt) => Revalidate();

        private void OnPumpStateChanged(PumpStateChanged evt) => Revalidate();

        private void Revalidate()
        {
            if (_checks.Revalidate())
                SimEvents.Publish(new ChecksChanged());
        }
    }
}
