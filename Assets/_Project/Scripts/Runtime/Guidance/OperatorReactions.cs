using System.Collections;
using LotoSim.Core;
using LotoSim.Devices;
using LotoSim.Evaluation;
using TMPro;
using UnityEngine;

namespace LotoSim.Guidance
{
    /// <summary>
    /// El operador comenta los errores graves con un globo de texto y se corre cuando le avisan
    /// que la bomba vuelve a arrancar. Una frase por vez, sin interrumpir.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OperatorReactions : MonoBehaviour
    {
        private const string NotifyRestoreFlag = "notify.restore";

        [SerializeField]
        private GameObject _balloon;

        [SerializeField]
        private TMP_Text _balloonText;

        [SerializeField, Tooltip("Dónde se para al terminar el trabajo, cerca de la bomba")]
        private Vector3 _nearPump;

        [SerializeField]
        private float _walkSpeed = 1.4f;

        [SerializeField]
        private float _visibleSeconds = 4f;

        [SerializeField, Tooltip("Espera mínima entre una frase y la siguiente")]
        private float _cooldownSeconds = 8f;

        private Vector3 _home;
        private Coroutine _walk;
        private string _pending;
        private float _hideAt;
        private float _nextAllowed;

        private void Awake()
        {
            _home = transform.position;
            _balloon.SetActive(false);
        }

        private void OnEnable()
        {
            SimEvents.Subscribe<MistakeMade>(OnMistakeMade);
            SimEvents.Subscribe<FlagRaised>(OnFlagRaised);
        }

        private void OnDisable()
        {
            SimEvents.Unsubscribe<MistakeMade>(OnMistakeMade);
            SimEvents.Unsubscribe<FlagRaised>(OnFlagRaised);
        }

        private void Update()
        {
            if (_balloon.activeSelf)
            {
                FaceCamera();
                if (Time.time >= _hideAt)
                    _balloon.SetActive(false);
            }
            // La frase espera a que termine el corte a negro.
            if (_pending == null || DangerCut.IsOpen)
                return;
            _balloonText.text = _pending;
            _pending = null;
            _balloon.SetActive(true);
            FaceCamera();
            _hideAt = Time.time + _visibleSeconds;
        }

        private void OnMistakeMade(MistakeMade evt)
        {
            if (string.IsNullOrEmpty(evt.Mistake.Reaction) || Time.time < _nextAllowed)
                return;
            _pending = evt.Mistake.Reaction;
            _nextAllowed = Time.time + _cooldownSeconds;
        }

        private void OnFlagRaised(FlagRaised evt)
        {
            if (evt.Key == PumpCasing.MaintenanceDoneFlag)
                WalkTo(_nearPump);
            else if (evt.Key == NotifyRestoreFlag)
                WalkTo(_home);
        }

        private void WalkTo(Vector3 destination)
        {
            if (_walk != null)
                StopCoroutine(_walk);
            _walk = StartCoroutine(WalkRoutine(destination));
        }

        private IEnumerator WalkRoutine(Vector3 destination)
        {
            while ((transform.position - destination).sqrMagnitude > 0.0001f)
            {
                transform.position = Vector3.MoveTowards(transform.position, destination, _walkSpeed * Time.deltaTime);
                yield return null;
            }
            _walk = null;
        }

        private void FaceCamera()
        {
            var camera = Camera.main;
            if (camera == null)
                return;
            var away = _balloon.transform.position - camera.transform.position;
            away.y = 0f;
            if (away.sqrMagnitude > 0.001f)
                _balloon.transform.rotation = Quaternion.LookRotation(away);
        }
    }
}
