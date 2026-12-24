using System.Collections;
using LotoSim.Core;
using LotoSim.Evaluation;
using NUnit.Framework;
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
            WearPpe();
            AssertStep("S1");
            Prepare();
            Assert.IsTrue(Kit.IsCollected);
            AssertStep("S2");
            yield return NotifyAndStop();
            AssertStep("S3");
            yield return Isolate();
            AssertStep("S4");
            LockOut();
            AssertStep("S5");
            yield return Bleed();
            AssertStep("S6");
            yield return Verify();
            yield return Work();

            AssertStep("S7");
            PickUpTools();
            Use("V-103");
            NotifyRestore();
            RemoveLocks();
            Use("LOTO-STATION");
            Use("V-101");
            Use("V-102");
            Use("DS-101");
            Use("StartButton");
            yield return null;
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
            AssertMistakes(MistakeIds.SwitchUnderLoad, MistakeIds.PpeMissing);
        }
    }
}
