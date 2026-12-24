using System.Collections;
using LotoSim.Core;
using LotoSim.Devices;
using LotoSim.Evaluation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LotoSim.Tests
{
    /// <summary>Caminos inseguros que antes se podían completar o aprobar (AUDIT_V2.md, E1 a E7).</summary>
    public class UnsafePathTests : PumpRoomTestBase
    {
        [UnityTest]
        public IEnumerator Work_LocksRemovedAfterVerifying_IsRejectedAndReported()
        {
            yield return DoUntilVerified();
            Kit.ClearSelection();
            Remove("DS-101", 2);

            Use("P-101");
            yield return new WaitForSecondsRealtime(1f);

            Assert.IsFalse(Signals.HasFlag(PumpCasing.MaintenanceDoneFlag), "Sin candado el trabajo no se debe completar");
            AssertMistakes(MistakeIds.LockRemovedEarly, MistakeIds.WorkWithoutVerify);
            AssertStep("S4");
        }

        [UnityTest]
        public IEnumerator Work_PumpRunning_IsRejected()
        {
            WearPpe();
            Use("P-101");
            yield return new WaitForSecondsRealtime(1f);

            Assert.IsTrue(Pump.IsRunning);
            Assert.IsFalse(Signals.HasFlag(PumpCasing.MaintenanceDoneFlag));
            AssertMistakes(MistakeIds.WorkWithoutVerify);
        }

        [UnityTest]
        public IEnumerator Tryout_PumpEnergizedAgain_DoesNotVerifyIsolation()
        {
            yield return DoUntilLockedOut();
            yield return Bleed();
            AssertStep("S6");

            Kit.ClearSelection();
            Remove("DS-101", 2);
            Use("DS-101");
            Use("StartButton");
            yield return null;
            yield return null;

            Assert.IsTrue(Pump.IsRunning, "Sin candado y con energía la bomba arranca");
            Assert.IsFalse(Runner.Progress.IsTaskDone("S6.tryout"), "Si la bomba arranca, la prueba no está aprobada");
            Assert.IsFalse(Services.Get<IsolationMonitor>().IsVerified);
        }

        [UnityTest]
        public IEnumerator Isolation_Undone_ReopensStepAndCanBeRedone()
        {
            yield return DoUntilVerified();
            Kit.ClearSelection();
            Remove("DS-101", 2);
            Use("DS-101");
            AssertStep("S3");

            Use("DS-101");
            AssertStep("S4");
            Place("DS-101", LotoItemType.Padlock, LotoItemType.Tag);
            AssertStep("S6"); // la purga sigue abierta y en 0 bar
            Assert.IsFalse(CanVerifyWithoutRepeating(), "La verificación anterior ya no vale");

            yield return Verify();
            yield return Work();
            AssertStep("S7");
        }

        private static bool CanVerifyWithoutRepeating() => Services.Get<IsolationMonitor>().IsVerified;

        [UnityTest]
        public IEnumerator FinishEarly_ShowsIncompleteReport_NeverPassed()
        {
            WearPpe();
            yield return null;
            Tracker.FinishEarly();

            Assert.AreEqual(GameState.Completed, GameFlow.State);
            Assert.IsNotNull(Tracker.LastReport);
            Assert.IsFalse(Tracker.LastReport.Completed);
            Assert.AreEqual(100, Tracker.LastReport.Score);
            Assert.IsFalse(Tracker.LastReport.Passed);
        }

        [UnityTest]
        public IEnumerator RepeatedCritical_AddsPenaltyEachTime()
        {
            WearPpe();
            for (int i = 0; i < 2; i++)
            {
                Use("V-103"); // abre con presión
                yield return null;
                Use("V-103"); // cierra
                yield return null;
            }
            Tracker.FinishEarly();

            AssertMistakes(MistakeIds.PressurizedBleed);
            Assert.AreEqual(2, Tracker.LastReport.Mistakes[0].Count);
            Assert.AreEqual(100 - 2 * SessionReport.CriticalPenalty, Tracker.LastReport.Score);
        }

        [UnityTest]
        public IEnumerator Prompt_WrongItem_ExplainsOnlyInGuidedMode()
        {
            WearPpe();
            Prepare();
            yield return NotifyAndStop();
            yield return Isolate();
            Kit.Select(LotoItemType.Padlock);

            StringAssert.Contains("bloqueo de válvula", PromptOf("V-102"));
            Assert.IsFalse(CanUse("V-102"), "Con el candado en mano la válvula cerrada no se debe volver a abrir");

            SessionContext.Mode = GameMode.Assessment;
            StringAssert.DoesNotContain("bloqueo de válvula", PromptOf("V-102"));
            Assert.IsFalse(CanUse("V-102"));
        }
    }
}
