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

        private const int SparkCount = 60;
        private ParticleSystem _sparks;

        private void Awake()
        {
            _sparks = BuildSparks();
            _spark.SetActive(false);
        }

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
            _sparks.Emit(SparkCount);
            yield return new WaitForSeconds(_sparkSeconds);
            _spark.SetActive(false);
        }

        /// <summary>Chispas que saltan hacia la sala y caen. Van aparte del destello, que dura mucho menos.</summary>
        private ParticleSystem BuildSparks()
        {
            var holder = new GameObject("Sparks");
            holder.transform.SetParent(_spark.transform.parent, false);
            holder.transform.SetPositionAndRotation(_spark.transform.position, Quaternion.LookRotation(Vector3.back + Vector3.up * 0.4f));
            var sparks = holder.AddComponent<ParticleSystem>();
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = sparks.main;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 2.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.004f, 0.009f);
            main.gravityModifier = 0.7f;
            main.maxParticles = SparkCount;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = sparks.emission;
            emission.enabled = false;
            var shape = sparks.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 65f;
            shape.radius = 0.02f;
            var size = sparks.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));
            var view = holder.GetComponent<ParticleSystemRenderer>();
            view.renderMode = ParticleSystemRenderMode.Stretch;
            view.velocityScale = 0.03f;
            view.lengthScale = 2f;
            view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var material = new Material(_spark.GetComponentInChildren<MeshRenderer>(true).sharedMaterial);
            material.SetColor("_BaseColor", new Color(1f, 0.4f, 0.05f));
            material.SetColor("_EmissionColor", new Color(1.5f, 0.45f, 0.03f));
            view.sharedMaterial = material;
            return sparks;
        }

        private void OnDestroy()
        {
            if (_sparks != null)
                Destroy(_sparks.GetComponent<ParticleSystemRenderer>().sharedMaterial);
        }
    }
}
