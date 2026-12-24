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
        private const float TurnDegreesPerSecond = 300f;
        private static readonly int WalkingId = Animator.StringToHash("Walking");

        [SerializeField]
        private GameObject _balloon;

        [SerializeField]
        private TMP_Text _balloonText;

        [SerializeField, Tooltip("Dónde se para al terminar el trabajo, cerca de la bomba")]
        private Vector3 _nearPump;

        [SerializeField, Tooltip("Hacia dónde mira cuando se para cerca de la bomba")]
        private Vector3 _pumpPosition = new(0.6f, 0f, 1f);

        [SerializeField, Tooltip("El personaje. Gira solo: el rótulo y el globo quedan quietos")]
        private Animator _body;

        [SerializeField, Tooltip("m/s. Tiene que ir con el paso de la animación o patina")]
        private float _walkSpeed = 1.15f;

        [SerializeField]
        private float _visibleSeconds = 4f;

        [SerializeField, Tooltip("Espera mínima entre una frase y la siguiente")]
        private float _cooldownSeconds = 8f;

        private Vector3 _home;
        private Quaternion _homeFacing;
        private Coroutine _walk;
        private string _pending;
        private float _hideAt;
        private float _nextAllowed;

        private void Awake()
        {
            _home = transform.position;
            _homeFacing = _body.transform.rotation;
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
                WalkTo(_nearPump, Facing(_pumpPosition - _nearPump));
            else if (evt.Key == NotifyRestoreFlag)
                WalkTo(_home, _homeFacing);
        }

        private void WalkTo(Vector3 destination, Quaternion finalFacing)
        {
            if (_walk != null)
                StopCoroutine(_walk);
            _walk = StartCoroutine(WalkRoutine(destination, finalFacing));
        }

        private IEnumerator WalkRoutine(Vector3 destination, Quaternion finalFacing)
        {
            while ((transform.position - destination).sqrMagnitude > 0.0001f)
            {
                // Primero gira y después avanza: si no, camina de costado.
                bool aligned = Turn(Facing(destination - transform.position));
                _body.SetBool(WalkingId, aligned);
                if (aligned)
                    transform.position = Vector3.MoveTowards(transform.position, destination, _walkSpeed * Time.deltaTime);
                yield return null;
            }
            _body.SetBool(WalkingId, false);
            while (Quaternion.Angle(_body.transform.rotation, finalFacing) > 0.5f)
            {
                Turn(finalFacing);
                yield return null;
            }
            _walk = null;
        }

        /// <summary>Gira un poco hacia ese lado. Devuelve si ya mira más o menos para ahí.</summary>
        private bool Turn(Quaternion facing)
        {
            var body = _body.transform;
            body.rotation = Quaternion.RotateTowards(body.rotation, facing, TurnDegreesPerSecond * Time.deltaTime);
            return Quaternion.Angle(body.rotation, facing) < 30f;
        }

        private static Quaternion Facing(Vector3 way)
        {
            way.y = 0f;
            return way.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(way) : Quaternion.identity;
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
