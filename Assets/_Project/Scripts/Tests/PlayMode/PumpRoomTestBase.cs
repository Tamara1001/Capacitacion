using System.Collections;
using System.Collections.Generic;
using LotoSim.Core;
using LotoSim.Devices;
using LotoSim.Evaluation;
using LotoSim.Interaction;
using LotoSim.Procedure;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LotoSim.Tests
{
    /// <summary>
    /// Base para tests sobre la sala real: carga la escena e interactúa con sus objetos sin input.
    /// Los métodos de fase (WearPpe, Isolate…) hacen bien esa parte del procedimiento.
    /// </summary>
    public abstract class PumpRoomTestBase
    {
        private sealed class ScriptedInteractor : IInteractor
        {
            public ScriptedInteractor(LotoKit kit, Transform origin)
            {
                Kit = kit;
                ViewOrigin = origin;
            }

            public Transform ViewOrigin { get; }
            public LotoKit Kit { get; }
        }

        private ScriptedInteractor _interactor;

        protected LotoKit Kit => _interactor.Kit;
        protected ProcedureRunner Runner { get; private set; }
        protected PumpSystem Pump { get; private set; }
        protected AssessmentTracker Tracker { get; private set; }

        [UnitySetUp]
        public IEnumerator LoadRoom()
        {
            SessionContext.Mode = GameMode.Guided;
            yield return SceneManager.LoadSceneAsync("PumpRoom");
            yield return null;

            GameFlow.SetState(GameState.Playing);
            var kit = Object.FindFirstObjectByType<LotoKit>();
            _interactor = new ScriptedInteractor(kit, kit.transform);
            Runner = Services.Get<ProcedureRunner>();
            Pump = Services.Get<PumpSystem>();
            Tracker = Services.Get<AssessmentTracker>();
            Assert.IsNotNull(Runner, "Falta ProcedureRunner en la escena");
            Assert.IsNotNull(Services.Get<IsolationMonitor>(), "Falta IsolationMonitor en la escena");
        }

        [TearDown]
        public void RestoreGlobals()
        {
            Time.timeScale = 1f;
            SessionContext.Mode = GameMode.Guided;
            DialogueSession.Close();
        }

        // ---------------------------------------------------------------- Fases bien hechas

        protected void WearPpe()
        {
            Use("PPE-HELMET");
            Use("PPE-GLASSES");
            Use("PPE-GLOVES");
        }

        protected void Prepare()
        {
            Use("WORK-ORDER");
            DialogueSession.Choose(0);
            Use("PLATE-DS-101");
            Use("PLATE-V-101");
            Use("PLATE-V-102");
            Use("PLATE-V-103");
            Use("LOTO-STATION");
        }

        protected IEnumerator NotifyAndStop()
        {
            Use("OPERATOR");
            DialogueSession.Choose(1);
            Use("StopButton");
            yield return null;
            Assert.IsFalse(Pump.IsRunning, "STOP debe detener la bomba");
        }

        protected IEnumerator Isolate()
        {
            Use("DS-101");
            Use("V-102");
            Use("V-101");
            yield return null;
        }

        protected void LockOut()
        {
            Place("DS-101", LotoItemType.Padlock, LotoItemType.Tag);
            Place("V-102", LotoItemType.ValveLockout, LotoItemType.Padlock, LotoItemType.Tag);
            Place("V-101", LotoItemType.ValveLockout, LotoItemType.Padlock, LotoItemType.Tag);
        }

        protected IEnumerator Bleed()
        {
            Use("V-103");
            Time.timeScale = 5f;
            float timeout = Time.time + 10f;
            while (!Pump.IsDepressurized && Time.time < timeout)
                yield return null;
            Time.timeScale = 1f;
            yield return null;
            Assert.IsTrue(Pump.IsDepressurized, "La purga debe llevar la presión a 0");
        }

        protected IEnumerator Verify()
        {
            Use("StartButton");
            yield return null;
            Assert.IsFalse(Pump.IsRunning, "Con el aislamiento aplicado la bomba no debe arrancar");
            Use("StopButton");
            Use("PI-101");
        }

        protected IEnumerator Work()
        {
            Use("P-101");
            float timeout = Time.realtimeSinceStartup + 3f; // fundido del mantenimiento
            while (!Signals.HasFlag(PumpCasing.MaintenanceDoneFlag) && Time.realtimeSinceStartup < timeout)
                yield return null;
            Assert.IsTrue(Signals.HasFlag(PumpCasing.MaintenanceDoneFlag), "El trabajo debía completarse");
        }

        protected void PickUpTools()
        {
            Use("TOOL-WRENCH");
            Use("TOOL-SCREWDRIVER");
        }

        protected void NotifyRestore()
        {
            Use("OPERATOR");
            DialogueSession.Choose(0);
        }

        protected void RemoveLocks()
        {
            Kit.ClearSelection();
            Remove("DS-101", 2);
            Remove("V-102", 3);
            Remove("V-101", 3);
        }

        /// <summary>De la llegada a la sala hasta los bloqueos puestos (listo para purgar).</summary>
        protected IEnumerator DoUntilLockedOut()
        {
            WearPpe();
            Prepare();
            yield return NotifyAndStop();
            yield return Isolate();
            LockOut();
        }

        protected IEnumerator DoUntilVerified()
        {
            yield return DoUntilLockedOut();
            yield return Bleed();
            yield return Verify();
        }

        protected IEnumerator DoUntilWorkDone()
        {
            yield return DoUntilVerified();
            yield return Work();
        }

        // ---------------------------------------------------------------- Acciones

        protected void Use(string objectName)
        {
            var interactable = Find(objectName);
            Assert.IsTrue(interactable.CanInteract(_interactor),
                $"'{objectName}' no permite interactuar: {interactable.GetPrompt(_interactor)}");
            interactable.Interact(_interactor);
        }

        protected bool CanUse(string objectName) => Find(objectName).CanInteract(_interactor);

        protected string PromptOf(string objectName) => Find(objectName).GetPrompt(_interactor);

        protected void Place(string deviceName, params LotoItemType[] items)
        {
            foreach (var item in items)
            {
                if (Kit.Selected != item)
                    Kit.Select(item);
                Use(deviceName);
                Assert.IsTrue(DeviceRegistry.Get(deviceName).Socket.Has(item), $"No se colocó {item} en {deviceName}");
            }
        }

        protected void Remove(string deviceName, int count)
        {
            for (int i = 0; i < count; i++)
                Use(deviceName);
        }

        private static IInteractable Find(string objectName)
        {
            var go = GameObject.Find(objectName);
            Assert.IsNotNull(go, $"No existe el objeto '{objectName}'");
            var interactable = go.GetComponent<IInteractable>();
            Assert.IsNotNull(interactable, $"'{objectName}' no es interactuable");
            return interactable;
        }

        // ---------------------------------------------------------------- Comprobaciones

        protected void AssertStep(string stepId)
        {
            var current = Runner.CurrentStep;
            Assert.IsNotNull(current, $"Se esperaba el paso {stepId} pero el procedimiento terminó");
            Assert.AreEqual(stepId, current.Id, $"Paso actual inesperado: {DescribePending()}");
        }

        protected void AssertMistakes(params string[] expected)
        {
            var actual = new List<string>();
            foreach (var record in Tracker.Records)
                actual.Add(record.Mistake.Id);
            CollectionAssert.AreEquivalent(expected, actual, "Errores registrados: " + string.Join(", ", actual));
        }

        private string DescribePending()
        {
            var progress = Runner.Progress;
            var step = progress.CurrentStep;
            for (int t = 0; t < step.Tasks.Count; t++)
            {
                if (!progress.IsTaskDone(progress.CurrentStepIndex, t))
                    return $"{step.Id} pendiente: {step.Tasks[t].Description}";
            }
            return step.Id;
        }
    }
}
