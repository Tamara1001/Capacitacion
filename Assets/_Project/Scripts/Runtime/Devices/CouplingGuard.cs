using LotoSim.Core;
using UnityEngine;

namespace LotoSim.Devices
{
    /// <summary>
    /// Protector del acoplamiento GUARD-101. Retirarlo es la primera acción del trabajo y exige habilitación;
    /// se vuelve a colocar recién con el trabajo terminado.
    /// </summary>
    public sealed class CouplingGuard : Device
    {
        public const string Id = "GUARD-101";
        public const string RemovedFlag = "seal.guard.off";
        private const float MoveSeconds = 0.8f;
        private const float LiftMeters = 0.35f;

        [SerializeField, Tooltip("Dónde queda apoyado al retirarlo (posición local)")]
        private Vector3 _removedPosition;

        [SerializeField]
        private Vector3 _removedEuler;

        private Vector3 _placedPosition;
        private Quaternion _placedRotation;
        private bool _isRemoved;
        private Coroutine _move;

        public override DeviceState State => _isRemoved ? DeviceState.Open : DeviceState.Closed;

        protected override string OperatePrompt =>
            _isRemoved ? "Colocar el protector del acoplamiento" : "Retirar el protector del acoplamiento";

        protected override void Awake()
        {
            base.Awake();
            _placedPosition = transform.localPosition;
            _placedRotation = transform.localRotation;
        }

        protected override bool CanOperate(out string reason)
        {
            bool workDone = Signals.HasFlag(PumpCasing.MaintenanceDoneFlag);
            reason = null;
            if (_isRemoved && !workDone)
                reason = SessionContext.IsGuided ? "Primero terminá el cambio de sello" : "Protector del acoplamiento retirado";
            else if (!_isRemoved && workDone)
                reason = "Protector del acoplamiento colocado";
            return reason == null;
        }

        protected override void Operate()
        {
            if (!_isRemoved && !WorkGate.TryAuthorize("S6.guard"))
                return;
            _isRemoved = !_isRemoved;
            if (_move != null)
                StopCoroutine(_move);
            _move = Tween.MoveLocal(this, transform,
                _isRemoved ? _removedPosition : _placedPosition,
                _isRemoved ? Quaternion.Euler(_removedEuler) : _placedRotation, MoveSeconds, LiftMeters);
            if (_isRemoved)
                Signals.RaiseFlag(RemovedFlag);
            PublishState();
        }
    }
}
