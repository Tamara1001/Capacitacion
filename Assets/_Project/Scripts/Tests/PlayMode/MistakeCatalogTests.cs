using System;
using System.Collections;
using System.Collections.Generic;
using LotoSim.Core;
using LotoSim.Evaluation;
using LotoSim.Interaction;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LotoSim.Tests
{
    /// <summary>
    /// Un escenario por cada error del catálogo: se comete sólo ese error y se comprueba que
    /// se registre ése y ningún otro. Un error nuevo sin escenario hace fallar el test de cobertura.
    /// </summary>
    public class MistakeCatalogTests : PumpRoomTestBase
    {
        private static readonly string[] MistakeCases =
        {
            "PPE_CAP", "PPE_CLOTH_GLOVES", "PPE_HEADPHONES", MistakeIds.PpeMissing,
            "ID_WRONG_DS100", "ID_WRONG_DS102", "NOTIFY_WRONG", "NOTIFY_RESTORE_WRONG",
            MistakeIds.ValveCloseOrder, MistakeIds.TagWithoutLock, MistakeIds.RestoreNoNotify,
            MistakeIds.RestoreValveOrder, MistakeIds.RestoreTools, MistakeIds.RestoreBleedOpen,
            MistakeIds.SwitchUnderLoad, MistakeIds.Deadhead, MistakeIds.PressurizedBleed,
            MistakeIds.WorkWithoutVerify, MistakeIds.LockRemovedEarly,
            MistakeIds.PermitMissing, MistakeIds.PermitWrong, MistakeIds.PpeHearing, MistakeIds.PpeElectrical,
            MistakeIds.PpeMechanical, MistakeIds.TagWrongData, MistakeIds.SuctionClosedRunning,
            MistakeIds.TesterNotProven, MistakeIds.WorkNotReady, MistakeIds.SealWrongPart, MistakeIds.GuardMissing
        };

        [UnityTest]
        public IEnumerator Mistake_WhenCommitted_IsTheOnlyOneReported([ValueSource(nameof(MistakeCases))] string mistakeId)
        {
            yield return Commit(mistakeId);
            yield return null;
            yield return null;
            AssertMistakes(mistakeId);
        }

        [UnityTest]
        public IEnumerator Catalog_EveryMistake_HasAScenario()
        {
            yield return null;
            var catalog = Resources.FindObjectsOfTypeAll<MistakeCatalog>();
            Assert.AreEqual(1, catalog.Length, "Se esperaba un único catálogo cargado");
            var ids = new List<string>();
            foreach (var mistake in catalog[0].Mistakes)
                ids.Add(mistake.Id);
            CollectionAssert.AreEquivalent(ids, MistakeCases);
        }

        private IEnumerator Commit(string mistakeId)
        {
            switch (mistakeId)
            {
                case "PPE_CAP":
                    Use("PPE-CAP");
                    break;
                case "PPE_CLOTH_GLOVES":
                    Use("PPE-CLOTH-GLOVES");
                    break;
                case "PPE_HEADPHONES":
                    Use("PPE-HEADPHONES");
                    break;
                case MistakeIds.PpeMissing:
                    SignPermit();
                    Use("PPE-HELMET");
                    Use("PPE-EARMUFFS");
                    Use("PPE-GLOVES");
                    yield return Stop();
                    Use("DS-101");
                    break;
                case "ID_WRONG_DS100":
                    Use("PLATE-DS-100");
                    break;
                case "ID_WRONG_DS102":
                    Use("PLATE-DS-102");
                    break;
                case "NOTIFY_WRONG":
                    Equip();
                    Prepare();
                    Use("OPERATOR");
                    DialogueSession.Choose(0);
                    break;
                case "NOTIFY_RESTORE_WRONG":
                    yield return DoUntilWorkDone();
                    Use("OPERATOR");
                    DialogueSession.Choose(1);
                    break;
                case MistakeIds.ValveCloseOrder:
                    Equip();
                    yield return Stop();
                    WearHands(HandPpe.Mechanical);
                    Use("V-101");
                    break;
                case MistakeIds.TagWithoutLock:
                    yield return DoUntilStopped();
                    WearHands(HandPpe.Electrical);
                    Use("DS-101");
                    Place("DS-101", LotoItemType.Tag);
                    break;
                case MistakeIds.RestoreNoNotify:
                    yield return DoUntilWorkDone();
                    UnlockValves();
                    break;
                case MistakeIds.RestoreValveOrder:
                    yield return DoUntilWorkDone();
                    LeaveReady();
                    UnlockValves();
                    Use("V-102");
                    break;
                case MistakeIds.RestoreTools:
                    yield return DoUntilWorkDone();
                    Use("GUARD-101");
                    Use("TOOL-WRENCH");
                    Use("TOOL-SCREWDRIVER"); // queda el sello usado
                    Use("V-103");
                    NotifyRestore();
                    UnlockSwitch();
                    Use("DS-101");
                    break;
                case MistakeIds.RestoreBleedOpen:
                    yield return DoUntilWorkDone();
                    Use("GUARD-101");
                    PickUpTools();
                    NotifyRestore();
                    UnlockValves();
                    Use("V-101");
                    break;
                case MistakeIds.SwitchUnderLoad:
                    Equip();
                    Use("DS-101");
                    break;
                case MistakeIds.Deadhead:
                    Equip();
                    WearHands(HandPpe.Mechanical);
                    Use("V-102");
                    yield return RunDeadheaded();
                    break;
                case MistakeIds.PressurizedBleed:
                    Equip();
                    WearHands(HandPpe.Mechanical);
                    Use("V-103");
                    break;
                case MistakeIds.WorkWithoutVerify:
                    yield return DoUntilLockedOut();
                    Use("GUARD-101");
                    break;
                case MistakeIds.LockRemovedEarly:
                    yield return DoUntilLockedOut();
                    UnlockSwitch();
                    break;
                case MistakeIds.PermitMissing:
                    WearPpe();
                    yield return Stop();
                    Use("DS-101");
                    break;
                case MistakeIds.PermitWrong:
                    Use("WORK-ORDER");
                    FormSession.Choose(1); // P-102
                    FormSession.Choose(0);
                    FormSession.Choose(2);
                    FormSession.Choose(3);
                    FormSession.Confirm();
                    break;
                case MistakeIds.PpeHearing:
                    Use("StopButton");
                    break;
                case MistakeIds.PpeElectrical:
                    Equip();
                    yield return Stop();
                    WearHands(HandPpe.Mechanical);
                    Use("DS-101");
                    break;
                case MistakeIds.PpeMechanical:
                    Equip();
                    yield return Stop();
                    Use("V-102"); // siguen puestos los guantes aislantes
                    break;
                case MistakeIds.TagWrongData:
                    Use("LOTO-STATION");
                    Use("LOTO-STATION");
                    FormSession.Choose(0); // P-102
                    FormSession.Choose(0);
                    FormSession.Choose(1);
                    break;
                case MistakeIds.SuctionClosedRunning:
                    Equip();
                    WearHands(HandPpe.Mechanical);
                    Use("V-101");
                    break;
                case MistakeIds.TesterNotProven:
                    yield return DoUntilStopped();
                    yield return LockOutSwitch();
                    Use("TERMINALS-DS-101");
                    break;
                case MistakeIds.WorkNotReady:
                    yield return DoUntilVerified();
                    Use("GUARD-101"); // falta delimitar y firmar
                    break;
                case MistakeIds.SealWrongPart:
                    yield return DoUntilVerified();
                    Authorize();
                    Use("GUARD-101");
                    Use("P-101");
                    Use("SEAL-SM-38");
                    break;
                case MistakeIds.GuardMissing:
                    yield return DoUntilWorkDone();
                    PickUpTools();
                    Use("V-103");
                    NotifyRestore();
                    UnlockSwitch();
                    Use("DS-101");
                    Use("StartButton");
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(mistakeId), mistakeId, "Error sin escenario");
            }
        }

        private IEnumerator RunDeadheaded()
        {
            float seconds = UnityEngine.Object.FindFirstObjectByType<HazardMonitor>().DeadheadTolerance;
            yield return null;
            AssertMistakes(); // cerrar la descarga un momento antes de parar es válido
            Time.timeScale = 20f;
            float until = Time.time + seconds + 2f;
            while (Time.time < until)
                yield return null;
            Time.timeScale = 1f;
        }
    }
}
