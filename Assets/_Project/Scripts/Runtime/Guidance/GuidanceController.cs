using System.Collections.Generic;
using LotoSim.Core;
using LotoSim.Devices;
using LotoSim.Evaluation;
using LotoSim.Interaction;
using LotoSim.Procedure;
using UnityEngine;

namespace LotoSim.Guidance
{
    /// <summary>
    /// Modo guiado: resalta los objetivos de las tareas pendientes con una etiqueta chica,
    /// dibuja fantasmas donde se puede colocar el dispositivo LOTO en mano y explica los errores.
    /// En modo evaluación no muestra nada de esto.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GuidanceController : MonoBehaviour
    {
        [SerializeField]
        private ProcedureRunner _runner;

        [SerializeField]
        private LotoKit _kit;

        [SerializeField, Tooltip("Etiqueta que se clona sobre cada objetivo")]
        private GuideMarker _markerTemplate;

        [SerializeField]
        private Color _pulseColor = new(1f, 0.78f, 0.16f);

        [SerializeField]
        private float _pulseSpeed = 2.2f;

        [SerializeField, Tooltip("Ángulo máximo entre la mirada y el objetivo para mostrar el texto de la tarea")]
        private float _labelAngle = 32f;

        private readonly List<HighlightTarget> _targets = new();
        private readonly List<HighlightTarget> _active = new();
        private readonly List<GuideMarker> _markers = new();
        private readonly Dictionary<string, string> _activeIds = new();
        private LotoSocket[] _sockets;
        private Transform _view;

        private static bool Enabled => SessionContext.IsGuided;

        private void Start()
        {
            _targets.AddRange(FindObjectsByType<HighlightTarget>(FindObjectsInactive.Include, FindObjectsSortMode.None));
            _sockets = FindObjectsByType<LotoSocket>(FindObjectsSortMode.None);
            if (Camera.main != null)
                _view = Camera.main.transform;
            RefreshTargets();
        }

        private void OnEnable()
        {
            SimEvents.Subscribe<StepStarted>(OnStepStarted);
            SimEvents.Subscribe<TaskCompleted>(OnTaskCompleted);
            SimEvents.Subscribe<StepReopened>(OnStepReopened);
            SimEvents.Subscribe<ProcedureCompleted>(OnProcedureCompleted);
            SimEvents.Subscribe<MistakeMade>(OnMistakeMade);
            SimEvents.Subscribe<SocketChanged>(OnSocketChanged);
            SimEvents.Subscribe<DeviceStateChanged>(OnDeviceStateChanged);
            if (_kit != null)
                _kit.Changed += RefreshGhosts;
        }

        private void OnDisable()
        {
            SimEvents.Unsubscribe<StepStarted>(OnStepStarted);
            SimEvents.Unsubscribe<TaskCompleted>(OnTaskCompleted);
            SimEvents.Unsubscribe<StepReopened>(OnStepReopened);
            SimEvents.Unsubscribe<ProcedureCompleted>(OnProcedureCompleted);
            SimEvents.Unsubscribe<MistakeMade>(OnMistakeMade);
            SimEvents.Unsubscribe<SocketChanged>(OnSocketChanged);
            SimEvents.Unsubscribe<DeviceStateChanged>(OnDeviceStateChanged);
            if (_kit != null)
                _kit.Changed -= RefreshGhosts;
        }

        private void LateUpdate()
        {
            if (_active.Count == 0 || _view == null)
                return;
            float intensity = 0.6f + 0.3f * Mathf.Sin(Time.time * _pulseSpeed);
            int labeled = ClosestToView();
            for (int i = 0; i < _active.Count; i++)
            {
                var target = _active[i];
                if (target == null || !target.isActiveAndEnabled)
                {
                    _markers[i].gameObject.SetActive(false);
                    continue;
                }
                target.Pulse(_pulseColor, intensity);
                // Al apuntar al objeto ya aparece la acción en pantalla: la etiqueta sobra.
                _markers[i].gameObject.SetActive(!target.IsHovered);
                _markers[i].Place(target.MarkerPosition(), _view, i == labeled);
            }
        }

        /// <summary>Con varios objetivos a la vez, sólo uno muestra el texto; el resto queda como un punto.</summary>
        private int ClosestToView()
        {
            int closest = -1;
            float best = _labelAngle;
            for (int i = 0; i < _active.Count; i++)
            {
                if (_active[i] == null || !_active[i].isActiveAndEnabled)
                    continue;
                float angle = Vector3.Angle(_view.forward, _active[i].MarkerPosition() - _view.position);
                if (angle >= best)
                    continue;
                best = angle;
                closest = i;
            }
            return closest;
        }

        private void OnStepStarted(StepStarted evt) => RefreshTargets();

        private void OnTaskCompleted(TaskCompleted evt) => RefreshTargets();

        private void OnStepReopened(StepReopened evt)
        {
            RefreshTargets();
            if (Enabled)
                Toasts.Show($"Se deshizo algo que ya estaba hecho. Volvés a: {evt.Step.Title}.", ToastKind.Warning);
        }

        private void OnProcedureCompleted(ProcedureCompleted evt)
        {
            SetActiveTargets(null);
            ClearGhosts();
        }

        private void OnSocketChanged(SocketChanged evt) => RefreshGhosts();

        private void OnDeviceStateChanged(DeviceStateChanged evt) => RefreshGhosts();

        private void OnMistakeMade(MistakeMade evt)
        {
            if (!Enabled)
                return;
            var mistake = evt.Mistake;
            bool critical = mistake.Severity == MistakeSeverity.Critical;
            Toasts.Show($"<b>{(critical ? "Error crítico" : "Error")}: {mistake.Title}</b>\n{mistake.Explanation}",
                critical ? ToastKind.Error : ToastKind.Warning);
        }

        private void RefreshTargets()
        {
            _activeIds.Clear();
            var progress = _runner != null ? _runner.Progress : null;
            var step = progress?.CurrentStep;
            if (Enabled && step != null)
            {
                for (int t = 0; t < step.Tasks.Count; t++)
                {
                    if (progress.IsTaskDone(progress.CurrentStepIndex, t))
                        continue;
                    foreach (var id in step.Tasks[t].HighlightIds)
                        _activeIds.TryAdd(id, step.Tasks[t].Description);
                    if (step.Ordered)
                        break;
                }
            }
            SetActiveTargets(_activeIds);
        }

        private void SetActiveTargets(Dictionary<string, string> ids)
        {
            foreach (var target in _active)
            {
                if (target != null)
                    target.SetHighlight(false);
            }
            _active.Clear();

            if (ids != null)
            {
                foreach (var target in _targets)
                {
                    foreach (var (id, description) in ids)
                    {
                        if (!target.HasId(id))
                            continue;
                        target.SetHighlight(true);
                        _active.Add(target);
                        while (_markers.Count < _active.Count)
                            _markers.Add(Instantiate(_markerTemplate, transform));
                        _markers[_active.Count - 1].SetText(description);
                        break;
                    }
                }
            }

            for (int i = 0; i < _markers.Count; i++)
                _markers[i].gameObject.SetActive(i < _active.Count);
        }

        private void RefreshGhosts()
        {
            if (_sockets == null)
                return;
            var selected = _kit != null ? _kit.Selected : LotoItemType.None;
            foreach (var socket in _sockets)
            {
                bool show = Enabled && selected != LotoItemType.None && socket.CanPlace(selected, out _);
                socket.ShowGhost(show ? selected : LotoItemType.None);
            }
        }

        private void ClearGhosts()
        {
            if (_sockets == null)
                return;
            foreach (var socket in _sockets)
                socket.ShowGhost(LotoItemType.None);
        }
    }
}
