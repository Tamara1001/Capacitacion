using System.Collections;
using LotoSim.Core;
using LotoSim.Evaluation;
using LotoSim.Interaction;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LotoSim.Tests
{
    /// <summary>
    /// Recorre el procedimiento completo de la P-101 interactuando con los objetos reales
    /// de la escena, sin input: valida cableado de escena + datos + lógica.
    /// </summary>
    public class ProcedureWalkthroughTests : PumpRoomTestBase
    {
        [UnityTest]
        public IEnumerator FullProcedure_CorrectSequence_CompletesAllSteps()
        {
            Assert.IsTrue(Pump.IsRunning, "La bomba debe arrancar en marcha");

            AssertStep("S0");
            Equip();
            AssertStep("S1");
            Prepare();
            Assert.IsTrue(Kit.IsCollected);
            AssertStep("S2");
            yield return NotifyAndStop();
            AssertStep("S3");
            yield return LockOutSwitch();
            yield return TryStart();
            MeasureVoltage();
            AssertStep("S4");
            yield return CloseValves();
            LockValves();
            AssertStep("S5");
            yield return Bleed();
            AssertStep("S6");
            Authorize();
            Work();
            AssertStep("S7");
            LeaveReady();
            AssertStep("S8");

            UnlockValves();
            Use("V-101");
            yield return new WaitForSeconds(0.5f); // se llena la carcasa
            Use("P-101"); // mirar el sello
            Use("V-102");
            UnlockSwitch();
            Use("DS-101");
            Use("StartButton");
            yield return new WaitForSeconds(1.5f);
            Use("PI-101");
            Use("P-101");
            Use("ZONE-CHAIN");
            Use("LOTO-STATION");
            Use("OPERATOR");
            DialogueSession.Choose(0);
            yield return null;

            Assert.IsTrue(Pump.IsRunning, "La bomba debe volver a operar");
            Assert.IsTrue(Runner.Progress.IsComplete, "El procedimiento debe completarse");
            Assert.AreEqual(GameState.Completed, GameFlow.State);

            AssertMistakes();
            Assert.IsNotNull(Tracker.LastReport);
            Assert.IsTrue(Tracker.LastReport.Completed);
            Assert.AreEqual(100, Tracker.LastReport.Score);
            Assert.IsTrue(Tracker.LastReport.Passed);
        }

        [UnityTest]
        public IEnumerator SwitchOffWhileRunning_WithoutPpe_ReportsBoth()
        {
            Use("DS-101");
            yield return null;
            AssertMistakes(MistakeIds.SwitchUnderLoad, MistakeIds.PermitMissing, MistakeIds.PpeMissing);
        }
    }
}
