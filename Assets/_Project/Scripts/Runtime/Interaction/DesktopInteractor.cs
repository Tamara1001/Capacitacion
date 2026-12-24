using LotoSim.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LotoSim.Interaction
{
    /// <summary>
    /// Interactor de escritorio: raycast desde el centro de la cámara + click.
    /// Es la única pieza de Interaction que lee input; en VR se reemplaza por un adaptador XR.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DesktopInteractor : MonoBehaviour, IInteractor
    {
        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private LotoKit _kit;

        [SerializeField, Tooltip("Distancia máxima para interactuar (m)")]
        private float _reach = 2f;

        [SerializeField, Tooltip("Distancia a la que se detecta un objeto y se pide acercarse (m)")]
        private float _detectRange = 6f;

        /// <summary>Distancia a la que se puede interactuar (m).</summary>
        public float Reach => _reach;

        private InputAction _interact;
        private InputAction _stow;
        private InputAction _cycle;
        private InputAction[] _slots;
        private bool _wasLockedLastFrame;
        private IInteractable _pressed;
        private float _holdSeconds;

        public Transform ViewOrigin => _camera.transform;
        public LotoKit Kit => _kit;

        /// <summary>Objeto apuntado (puede estar fuera de alcance).</summary>
        public IInteractable Target { get; private set; }
        public bool TargetInReach { get; private set; }
        public bool TargetEnabled { get; private set; }
        public string Prompt { get; private set; }
        /// <summary>Acción sostenida disponible sobre el objeto apuntado.</summary>
        public HoldAction? Hold { get; private set; }
        /// <summary>Avance del gesto de mantener, de 0 a 1.</summary>
        public float HoldProgress =>
            _pressed != null && Hold is { } hold ? Mathf.Clamp01(_holdSeconds / hold.Seconds) : 0f;

        private void Awake()
        {
            var actions = InputSystem.actions;
            _interact = actions.FindAction("Player/Interact", true);
            _stow = actions.FindAction("Player/Stow", true);
            _cycle = actions.FindAction("Player/CycleSlot", true);
            _slots = new[]
            {
                actions.FindAction("Player/Slot1", true),
                actions.FindAction("Player/Slot2", true),
                actions.FindAction("Player/Slot3", true),
                actions.FindAction("Player/Slot4", true),
                actions.FindAction("Player/Slot5", true)
            };
        }

        private void OnEnable() => InputSystem.actions.FindActionMap("Player", true).Enable();

        private void Update()
        {
            // El click que captura el cursor no debe interactuar a la vez.
            bool hasControl = CursorControl.HasControl;
            bool canAct = hasControl && _wasLockedLastFrame;
            _wasLockedLastFrame = hasControl;

            if (GameFlow.State != GameState.Playing)
            {
                ClearTarget();
                return;
            }
            if (Modal.IsOpen)
            {
                ClearTarget();
                HandleModalInput(canAct && _interact.WasPressedThisFrame());
                return;
            }
            if (OverlayMenu.IsOpen)
            {
                ClearTarget();
                return;
            }

            HandleKitInput();
            UpdateTarget();

            HandleInteract(canAct);
        }

        /// <summary>
        /// Sin acción sostenida se actúa al apretar. Si la hay, se actúa al completar el tiempo,
        /// o al soltar antes cuando el toque corto también hace algo.
        /// </summary>
        private void HandleInteract(bool canAct)
        {
            bool usable = canAct && Target != null && TargetInReach && TargetEnabled;
            if (usable && _interact.WasPressedThisFrame())
            {
                if (Hold == null)
                {
                    Target.Interact(this);
                    return;
                }
                _pressed = Target;
                _holdSeconds = 0f;
            }
            if (_pressed == null)
                return;
            if (!usable || Target != _pressed || Hold is not { } hold)
            {
                _pressed = null;
                return;
            }
            if (!_interact.IsPressed())
            {
                _pressed = null;
                if (hold.TapAlsoActs)
                    Target.Interact(this);
                return;
            }
            _holdSeconds += Time.deltaTime;
            if (_holdSeconds < hold.Seconds)
                return;
            _pressed = null;
            ((IHoldInteractable)Target).InteractHold(this);
        }

        private void HandleModalInput(bool clicked)
        {
            if (DangerCut.IsOpen)
            {
                if (clicked || SlotPressed(0))
                    DangerCut.Dismiss();
                return;
            }
            // Una sola respuesta por frame: la siguiente página no tiene que recibir la misma tecla.
            for (int i = 0; i < _slots.Length; i++)
            {
                if (!SlotPressed(i))
                    continue;
                if (FormSession.IsOpen)
                    FormSession.Choose(i);
                else
                    DialogueSession.Choose(i);
                return;
            }
            if (clicked)
                FormSession.Confirm();
        }

        private bool SlotPressed(int index) =>
            _slots[index].WasPressedThisFrame() || TextKeyBridge.Typed((char)('1' + index));

        private void HandleKitInput()
        {
            if (_kit == null)
                return;
            if (_slots[0].WasPressedThisFrame() || TextKeyBridge.Typed('1')) _kit.Select(LotoItemType.Padlock);
            if (_slots[1].WasPressedThisFrame() || TextKeyBridge.Typed('2')) _kit.Select(LotoItemType.Tag);
            if (_slots[2].WasPressedThisFrame() || TextKeyBridge.Typed('3')) _kit.Select(LotoItemType.ValveLockout);
            if (_stow.WasPressedThisFrame() || TextKeyBridge.Typed('r')) _kit.ClearSelection();

            if ((Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame) || TextKeyBridge.Typed('g'))
                Services.Get<HandProtection>()?.Cycle();

            float scroll = _cycle.ReadValue<float>();
            if (Mathf.Abs(scroll) > 0.01f && _cycle.WasPressedThisFrame())
                _kit.Cycle(scroll > 0f ? -1 : 1);
        }

        private void UpdateTarget()
        {
            var ray = new Ray(_camera.transform.position, _camera.transform.forward);
            if (!Physics.Raycast(ray, out var hit, _detectRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                ClearTarget();
                return;
            }

            Target = hit.collider.GetComponentInParent<IInteractable>();
            if (Target == null)
            {
                ClearTarget();
                return;
            }

            TargetInReach = hit.distance <= _reach;
            Hold = Target is IHoldInteractable holdable && holdable.TryGetHold(this, out var hold) ? hold : null;
            TargetEnabled = Hold != null || Target.CanInteract(this);
            Prompt = TargetInReach ? Target.GetPrompt(this) : "Acercate";
        }

        private void ClearTarget()
        {
            Target = null;
            TargetInReach = false;
            TargetEnabled = false;
            Prompt = null;
            Hold = null;
            _pressed = null;
        }
    }
}
