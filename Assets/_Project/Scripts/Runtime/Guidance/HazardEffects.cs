using System.Collections;
using LotoSim.Core;
using LotoSim.Devices;
using LotoSim.Evaluation;
using UnityEngine;

namespace LotoSim.Guidance
{
    /// <summary>Consecuencias visibles: chispa única al cortar bajo carga y agua por la purga mientras exista la causa.</summary>
    [DisallowMultipleComponent]
    public sealed class HazardEffects : MonoBehaviour
    {
        [SerializeField]
        private PumpSystem _pump;

        [SerializeField]
        private Valve _bleed;

        [SerializeField, Tooltip("Destello en DS-101")]
        private GameObject _spark;

        [SerializeField, Tooltip("Hilo de agua del drenaje normal")]
        private GameObject _drip;

        [SerializeField, Tooltip("Chorro cuando la purga se abre sin aislar")]
        private GameObject _jet;

        [SerializeField]
        private float _sparkSeconds = 0.12f;

        private void Awake() => _spark.SetActive(false);

        private void OnEnable() => SimEvents.Subscribe<MistakeMade>(OnMistakeMade);

        private void OnDisable() => SimEvents.Unsubscribe<MistakeMade>(OnMistakeMade);

        private void Update()
        {
            bool leaking = _pump.IsLeaking;
            bool draining = !leaking && _bleed.IsOpen && !_pump.IsDepressurized;
            if (_jet.activeSelf != leaking) _jet.SetActive(leaking);
            if (_drip.activeSelf != draining) _drip.SetActive(draining);
        }

        private void OnMistakeMade(MistakeMade evt)
        {
            if (evt.Mistake.Id == MistakeIds.SwitchUnderLoad)
                StartCoroutine(SparkRoutine());
        }

        // Un solo destello, sin parpadeo: por fotosensibilidad y confort en VR.
        private IEnumerator SparkRoutine()
        {
            _spark.SetActive(true);
            yield return new WaitForSeconds(_sparkSeconds);
            _spark.SetActive(false);
        }
    }
}
