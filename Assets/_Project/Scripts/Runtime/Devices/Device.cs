using LotoSim.Core;
using LotoSim.Interaction;
using UnityEngine;

namespace LotoSim.Devices
{
    /// <summary>
    /// Dispositivo identificable del equipo (seccionador, válvula…). Si tiene un LotoSocket,
    /// con un dispositivo en mano se coloca; con la mano vacía, un toque prueba la palanca trabada y
    /// mantener apretado retira lo que está puesto. Mover la palanca libre también pide mantener.
    /// </summary>
    public abstract class Device : MonoBehaviour, IHoldInteractable
    {
        private const float OperateSeconds = 0.5f;
        private const float RemoveSeconds = 0.8f;

        [SerializeField, Tooltip("Identificador según la tarjeta de LOTO, ej. DS-101")]
        private string _deviceId;

        [SerializeField, Tooltip("Nombre con artículo, ej. \"la válvula de descarga V-102\"")]
        private string _displayName;

        /// <summary>Se intentó mover una palanca bloqueada.</summary>
        public const string ProbeSignal = "lever.probe";

        private LotoSocket _socket;

        private enum ActionKind
        {
            Operate,
            Place,
            Probe,
            Blocked
        }

        public string DeviceId => _deviceId;
        public string DisplayName => _displayName;
        public LotoSocket Socket => _socket;
        public bool IsLocked => _socket != null && _socket.IsLocking;

        public abstract DeviceState State { get; }

        /// <summary>True si el dispositivo está en su posición segura (OFF / cerrado).</summary>
        public virtual bool IsIsolated => false;

        /// <summary>Qué hacer para dejarlo en posición segura.</summary>
        public virtual string IsolateHint => "Primero aislá el dispositivo";

        protected abstract string OperatePrompt { get; }

        protected virtual void Awake() => TryGetComponent(out _socket);

        protected virtual void OnEnable() => DeviceRegistry.Register(this);

        protected virtual void OnDisable() => DeviceRegistry.Unregister(this);

        public bool CanInteract(IInteractor interactor) => Resolve(interactor, out _) != ActionKind.Blocked;

        public string GetPrompt(IInteractor interactor)
        {
            Resolve(interactor, out var prompt);
            return prompt;
        }

        public void Interact(IInteractor interactor)
        {
            var selected = SelectedItem(interactor);
            switch (Resolve(interactor, out _))
            {
                case ActionKind.Place:
                    _socket.Place(interactor.Kit, selected);
                    break;
                case ActionKind.Probe:
                    ProbeLever();
                    break;
                case ActionKind.Operate:
                    Operate();
                    break;
            }
        }

        public bool TryGetHold(IInteractor interactor, out HoldAction hold)
        {
            hold = default;
            if (CanRemove(interactor))
            {
                hold = new HoldAction($"Retirar {LotoItems.WithArticle(_socket.TopItem)} de {_displayName}".Replace(" de el ", " del "), RemoveSeconds, true);
                return true;
            }
            if (Resolve(interactor, out var prompt) != ActionKind.Operate)
                return false;
            hold = new HoldAction(prompt, OperateSeconds, false);
            return true;
        }

        public void InteractHold(IInteractor interactor)
        {
            if (CanRemove(interactor))
                _socket.RemoveTop(interactor.Kit);
            else
                Interact(interactor);
        }

        private bool CanRemove(IInteractor interactor) =>
            _socket != null && _socket.HasAny && SelectedItem(interactor) == LotoItemType.None &&
            _socket.CanRemoveTop(interactor.Kit, out _);

        /// <summary>Intentar mover la palanca trabada comprueba que el candado realmente la sostiene.</summary>
        private void ProbeLever()
        {
            Signals.Emit(ProbeSignal);
            var isolation = Services.Get<IsolationMonitor>();
            if (isolation != null && isolation.Record(IsolationMonitor.Lever(_deviceId)))
                Toasts.Show($"{_deviceId}: la palanca no se mueve.", ToastKind.Success);
            else
                Toasts.Show(SessionContext.IsGuided
                    ? $"{_deviceId}: el bloqueo todavía no tiene candado."
                    : $"{_deviceId}: la palanca no se mueve.");
        }

        /// <summary>Permite que un dispositivo rechace la maniobra por su cuenta.</summary>
        protected virtual bool CanOperate(out string reason)
        {
            reason = null;
            return true;
        }

        protected abstract void Operate();

        protected void PublishState() => SimEvents.Publish(new DeviceStateChanged(_deviceId, State));

        private ActionKind Resolve(IInteractor interactor, out string prompt)
        {
            var selected = SelectedItem(interactor);
            string placeReason = null;

            if (_socket != null && selected != LotoItemType.None)
            {
                if (_socket.CanPlace(selected, out placeReason))
                {
                    prompt = $"Colocar {LotoItems.WithArticle(selected)} en {_displayName}";
                    return ActionKind.Place;
                }
                // Con un dispositivo LOTO en mano, un punto ya aislado no se vuelve a operar por error.
                if (IsIsolated)
                {
                    prompt = PlacePrompt(placeReason);
                    return ActionKind.Blocked;
                }
            }

            if (!IsLocked)
            {
                if (!CanOperate(out prompt))
                    return ActionKind.Blocked;
                prompt = OperatePrompt;
                return ActionKind.Operate;
            }

            if (selected == LotoItemType.None)
            {
                prompt = $"Probar si se mueve la palanca de {_deviceId}";
                return ActionKind.Probe;
            }

            prompt = placeReason != null ? PlacePrompt(placeReason) : "Bloqueado con LOTO: no se puede operar";
            return ActionKind.Blocked;
        }

        /// <summary>En evaluación no se explica qué falta: sería dar la respuesta.</summary>
        private static string PlacePrompt(string reason) =>
            SessionContext.IsGuided ? reason : "No se puede colocar acá";

        private static LotoItemType SelectedItem(IInteractor interactor) =>
            interactor.Kit != null ? interactor.Kit.Selected : LotoItemType.None;
    }
}
