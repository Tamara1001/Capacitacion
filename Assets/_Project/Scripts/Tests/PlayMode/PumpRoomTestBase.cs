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
    /// Los métodos de fase (Equip, LockOutSwitch…) hacen bien esa parte del procedimiento.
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
            Modal.Close();
        }

        // ---------------------------------------------------------------- Fases bien hechas

        protected void WearPpe()
        {
            Use("PPE-HELMET");
            Use("PPE-GLASSES");
            Use("PPE-EARMUFFS");
            Use("PPE-GLOVES");
            Use("PPE-MECH-GLOVES");
        }

        protected void SignPermit()
        {
            Use("WORK-ORDER");
            FormSession.Choose(0); // bomba P-101
            FormSession.Choose(0); // eléctrica
            FormSession.Choose(2); // hidráulica
            FormSession.Choose(3); // presión residual
            FormSession.Confirm();
            Assert.IsFalse(FormSession.IsOpen, "El permiso bien completado se debe firmar");
        }

        protected void FillTags()
        {
            Use("LOTO-STATION");
            FormSession.Choose(1); // P-101
            FormSession.Choose(0); // cambio de sello
            FormSession.Choose(1); // OT-0427
            Assert.IsFalse(FormSession.IsOpen, "La etiqueta bien completada se debe aceptar");
        }

        protected void Equip()
        {
            WearPpe();
            SignPermit();
        }

        protected void Prepare()
        {
            Use("PLATE-DS-101");
            Use("PLATE-V-101");
            Use("PLATE-V-102");
            Use("PLATE-V-103");
            Use("LOTO-STATION");
            FillTags();
        }

        protected IEnumerator NotifyAndStop()
        {
            Use("OPERATOR");
            DialogueSession.Choose(1);
            yield return Stop();
        }

        protected IEnumerator Stop()
        {
            Use("StopButton");
            yield return null;
            Assert.IsFalse(Pump.IsRunning, "STOP debe detener la bomba");
        }

        protected void WearHands(HandPpe hands) => Services.Get<HandProtection>().Wear(hands);

        protected IEnumerator LockOutSwitch()
        {
            WearHands(HandPpe.Electrical);
            Use("DS-101");
            yield return null;
            Place("DS-101", LotoItemType.Padlock, LotoItemType.Tag);
            Kit.ClearSelection();
            Use("DS-101"); // probar la palanca
        }

        protected IEnumerator TryStart()
        {
            Use("StartButton");
            yield return null;
            Assert.IsFalse(Pump.IsRunning, "Con el aislamiento aplicado la bomba no debe arrancar");
            Use("StopButton");
        }

        protected void MeasureVoltage()
        {
            Use("TEST-SOURCE");
            Use("TERMINALS-DS-101");
            Use("TEST-SOURCE");
        }

        protected IEnumerator CloseValves()
        {
            WearHands(HandPpe.Mechanical);
            Use("V-102");
            Use("V-101");
            yield return null;
        }

        protected void LockValves()
        {
            Place("V-102", LotoItemType.ValveLockout, LotoItemType.Padlock, LotoItemType.Tag);
            Place("V-101", LotoItemType.ValveLockout, LotoItemType.Padlock, LotoItemType.Tag);
            Kit.ClearSelection();
            Use("V-102"); // probar las palancas
            Use("V-101");
        }

        protected IEnumerator Bleed()
        {
            Use("V-103");
            yield return Drain();
            Use("PI-101");
            Use("BLEED-OUTLET");
        }

        protected IEnumerator Drain()
        {
            Time.timeScale = 5f;
            float timeout = Time.time + 10f;
            while (!Pump.IsDepressurized && Time.time < timeout)
                yield return null;
            Time.timeScale = 1f;
            yield return null;
            Assert.IsTrue(Pump.IsDepressurized, "La purga debe llevar la presión a 0");
        }

        protected void Authorize()
        {
            Use("ZONE-CHAIN");
            UI.TabletView.SignRegister();
        }

        protected void Work()
        {
            Use("GUARD-101");
            Use("P-101");
            Use("SEAL-SM-35");
            Use("P-101");
            Assert.IsTrue(Signals.HasFlag(PumpCasing.MaintenanceDoneFlag), "El trabajo debía completarse");
        }

        protected void PickUpTools()
        {
            Use("TOOL-WRENCH");
            Use("TOOL-SCREWDRIVER");
            Use("TOOL-OLD-SEAL");
        }

        protected void NotifyRestore()
        {
            Use("OPERATOR");
            DialogueSession.Choose(0);
        }

        /// <summary>Protector, herramientas, purga y aviso: lo que va antes de sacar los candados.</summary>
        protected void LeaveReady()
        {
            Use("GUARD-101");
            PickUpTools();
            Use("V-103");
            NotifyRestore();
        }

        protected void UnlockValves()
        {
            Kit.ClearSelection();
            WearHands(HandPpe.Mechanical);
            Remove("V-102", 3);
            Remove("V-101", 3);
        }

        protected void UnlockSwitch()
        {
            Kit.ClearSelection();
            WearHands(HandPpe.Electrical);
            Remove("DS-101", 2);
        }

        /// <summary>De la llegada a la sala hasta la bomba detenida.</summary>
        protected IEnumerator DoUntilStopped()
        {
            Equip();
            Prepare();
            yield return NotifyAndStop();
        }

        protected IEnumerator DoUntilElectricalSafe()
        {
            yield return DoUntilStopped();
            yield return LockOutSwitch();
            yield return TryStart();
            MeasureVoltage();
        }

        /// <summary>Hasta los tres puntos bloqueados y probados (listo para purgar).</summary>
        protected IEnumerator DoUntilLockedOut()
        {
            yield return DoUntilElectricalSafe();
            yield return CloseValves();
            LockValves();
        }

        protected IEnumerator DoUntilVerified()
        {
            yield return DoUntilLockedOut();
            yield return Bleed();
        }

        protected IEnumerator DoUntilWorkDone()
        {
            yield return DoUntilVerified();
            Authorize();
            Work();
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
            var device = (IHoldInteractable)Find(deviceName);
            for (int i = 0; i < count; i++)
            {
                Assert.IsTrue(device.TryGetHold(_interactor, out var hold) && hold.TapAlsoActs,
                    $"'{deviceName}' no permite retirar el dispositivo");
                device.InteractHold(_interactor);
            }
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
