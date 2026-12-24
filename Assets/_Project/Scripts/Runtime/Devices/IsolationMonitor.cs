using LotoSim.Core;
using UnityEngine;

namespace LotoSim.Devices
{
    /// <summary>
    /// Estado real del aislamiento de la P-101: si cada punto está bloqueado ahora y si el aislamiento
    /// se verificó (prueba de arranque sin respuesta y lectura de 0 bar) desde la última vez que se armó.
    /// Si se saca un candado o se mueve un punto, la verificación deja de valer.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IsolationMonitor : MonoBehaviour
    {
        [SerializeField]
        private PumpSystem _pump;

        [SerializeField, Tooltip("Dispositivos que tienen que estar aislados y con candado")]
        private string[] _isolationPoints = { "DS-101", "V-101", "V-102" };

        private bool _startRefused;
        private bool _zeroRead;

        /// <summary>Todos los puntos en posición segura, con candado (y bloqueo de válvula si corresponde).</summary>
        public bool IsLockedOut
        {
            get
            {
                foreach (var id in _isolationPoints)
                {
                    if (!IsPointLocked(id))
                        return false;
                }
                return true;
            }
        }

        /// <summary>Se puede intervenir: bloqueado, sin presión y verificado.</summary>
        public bool IsVerified => IsLockedOut && _pump.IsDepressurized && _startRefused && _zeroRead;

        private void Awake() => Services.Register(this);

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

        private static bool IsPointLocked(string deviceId)
        {
            var device = DeviceRegistry.Get(deviceId);
            if (device == null || device.Socket == null || !device.IsIsolated)
                return false;
            var socket = device.Socket;
            return socket.Has(LotoItemType.Padlock) &&
                   (!socket.RequiresLockout || socket.Has(LotoItemType.ValveLockout));
        }

        private void OnActionSignal(ActionSignal evt)
        {
            if (!IsLockedOut)
                return;
            if (evt.Key == ControlStation.StartRefusedSignal)
                _startRefused = true;
            else if (evt.Key == PressureGauge.ReadZeroSignal)
                _zeroRead = true;
        }

        private void OnDeviceStateChanged(DeviceStateChanged evt) => InvalidateIfUnlocked();

        private void OnSocketChanged(SocketChanged evt) => InvalidateIfUnlocked();

        private void OnPumpStateChanged(PumpStateChanged evt)
        {
            if (!evt.IsDepressurized)
                _zeroRead = false;
        }

        private void InvalidateIfUnlocked()
        {
            if (IsLockedOut)
                return;
            _startRefused = false;
            _zeroRead = false;
        }
    }
}
