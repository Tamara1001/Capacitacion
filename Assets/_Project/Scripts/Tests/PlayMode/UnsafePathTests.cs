using System.Collections;
using LotoSim.Core;
using LotoSim.Devices;
using LotoSim.Evaluation;
using LotoSim.Interaction;
using NUnit.Framework;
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
            Authorize();
            UnlockSwitch();

            WearHands(HandPpe.Mechanical);
            Use("GUARD-101");

            Assert.IsFalse(Signals.HasFlag(CouplingGuard.RemovedFlag), "Sin candado no se debe poder empezar");
            Assert.IsTrue(DangerCut.IsOpen, "Trabajar con energía sin controlar corta a negro");
            AssertMistakes(MistakeIds.LockRemovedEarly, MistakeIds.WorkWithoutVerify);
            AssertStep("S3");
        }

        [UnityTest]
        public IEnumerator Work_LockRemovedHalfway_StopsNextAction()
        {
            yield return DoUntilVerified();
            Authorize();
            Use("GUARD-101");
            UnlockSwitch();

            WearHands(HandPpe.Mechanical);
            Use("P-101");

            Assert.IsFalse(Signals.HasFlag(PumpCasing.OpenFlag), "La habilitación se controla en cada acción");
            AssertMistakes(MistakeIds.LockRemovedEarly, MistakeIds.WorkWithoutVerify);
        }

        [UnityTest]
        public IEnumerator Work_PumpRunning_IsRejected()
        {
            Equip();
            WearHands(HandPpe.Mechanical);
            Use("GUARD-101");
            yield return null;

            Assert.IsTrue(Pump.IsRunning);
            Assert.IsFalse(Signals.HasFlag(CouplingGuard.RemovedFlag));
            AssertMistakes(MistakeIds.WorkWithoutVerify);
        }

        [UnityTest]
        public IEnumerator Tryout_PumpEnergizedAgain_DoesNotVerifyIsolation()
        {
            yield return DoUntilVerified();
            AssertStep("S6");

            UnlockSwitch();
            Use("DS-101");
            Use("StartButton");
            yield return null;
            yield return null;

            Assert.IsTrue(Pump.IsRunning, "Sin candado y con energía la bomba arranca");
            Assert.IsFalse(Services.Get<IsolationMonitor>().IsValid(IsolationMonitor.Tryout));
            Assert.IsFalse(Services.Get<IsolationMonitor>().IsVerified);
        }

        [UnityTest]
        public IEnumerator Isolation_Undone_ReopensStepAndCanBeRedone()
        {
            yield return DoUntilVerified();
            UnlockSwitch();
            Use("DS-101");
            AssertStep("S3");

            yield return LockOutSwitch();
            Assert.IsFalse(Services.Get<IsolationMonitor>().IsVerified, "Las comprobaciones eléctricas anteriores ya no valen");
            yield return TryStart();
            MeasureVoltage();
            AssertStep("S4"); // sólo falta volver a los guantes mecánicos: lo hidráulico sigue bloqueado y comprobado

            WearHands(HandPpe.Mechanical);
            AssertStep("S6");
            Authorize();
            Work();
            AssertStep("S7");
        }

        [UnityTest]
        public IEnumerator Voltage_MeasuredWithoutProvingAfter_DoesNotCount()
        {
            yield return DoUntilStopped();
            yield return LockOutSwitch();
            yield return TryStart();
            Use("TEST-SOURCE");
            Use("TERMINALS-DS-101");
            Assert.IsFalse(Services.Get<IsolationMonitor>().IsValid(IsolationMonitor.Voltage));
            Use("TEST-SOURCE");
            Assert.IsTrue(Services.Get<IsolationMonitor>().IsValid(IsolationMonitor.Voltage));
            AssertMistakes();
        }

        [UnityTest]
        public IEnumerator DischargeClosedJustBeforeStop_IsNotAMistake()
        {
            Equip();
            Prepare();
            Use("OPERATOR");
            DialogueSession.Choose(1);
            WearHands(HandPpe.Mechanical);
            Use("V-102");
            yield return null;
            yield return Stop();
            yield return null;
            AssertMistakes();
        }

        [UnityTest]
        public IEnumerator HydraulicBeforeElectrical_WorksWithoutMistakes()
        {
            yield return DoUntilStopped();
            yield return CloseValves();
            LockValves();
            AssertStep("S3");
            yield return LockOutSwitch();
            yield return TryStart();
            MeasureVoltage();
            WearHands(HandPpe.Mechanical);
            AssertStep("S5");
            AssertMistakes();
        }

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
            Equip();
            WearHands(HandPpe.Mechanical);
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
            yield return DoUntilStopped();
            yield return CloseValves();
            Kit.Select(LotoItemType.Padlock);

            StringAssert.Contains("bloqueo de válvula", PromptOf("V-102"));
            Assert.IsFalse(CanUse("V-102"), "Con el candado en mano la válvula cerrada no se debe volver a abrir");

            SessionContext.Mode = GameMode.Assessment;
            StringAssert.DoesNotContain("bloqueo de válvula", PromptOf("V-102"));
            Assert.IsFalse(CanUse("V-102"));
        }

        [UnityTest]
        public IEnumerator Assessment_DangerCutAndOperator_DoNotGiveTheAnswer()
        {
            SessionContext.Mode = GameMode.Assessment;
            Use("GUARD-101");
            yield return null;

            Assert.IsTrue(DangerCut.IsOpen);
            StringAssert.DoesNotContain("DS-101", DangerCut.Text);
            StringAssert.DoesNotContain("purg", DangerCut.Text);
            foreach (var record in Tracker.Records)
                StringAssert.DoesNotContain("comprobá", record.Mistake.Reaction ?? string.Empty);
        }

        [UnityTest]
        public IEnumerator Assessment_WrongForm_IsAcceptedAndReported()
        {
            SessionContext.Mode = GameMode.Assessment;
            Use("WORK-ORDER");
            FormSession.Choose(1);
            FormSession.Choose(0);
            FormSession.Confirm();
            yield return null;

            Assert.IsFalse(FormSession.IsOpen);
            Assert.IsTrue(Signals.HasFlag("permit.signed"));
            AssertMistakes(MistakeIds.PermitWrong);
        }
    }
}
