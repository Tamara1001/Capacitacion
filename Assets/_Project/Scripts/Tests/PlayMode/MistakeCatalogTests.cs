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
            MistakeIds.WorkWithoutVerify, MistakeIds.LockRemovedEarly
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
                    Use("PPE-HELMET");
                    Use("StopButton");
                    yield return null;
                    Use("DS-101");
                    break;
                case "ID_WRONG_DS100":
                    Use("PLATE-DS-100");
                    break;
                case "ID_WRONG_DS102":
                    Use("PLATE-DS-102");
                    break;
                case "NOTIFY_WRONG":
                    WearPpe();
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
                    WearPpe();
                    Use("StopButton");
                    yield return null;
                    Use("V-101");
                    break;
                case MistakeIds.TagWithoutLock:
                    WearPpe();
                    Prepare();
                    yield return NotifyAndStop();
                    yield return Isolate();
                    Place("DS-101", LotoItemType.Tag);
                    break;
                case MistakeIds.RestoreNoNotify:
                    yield return DoUntilWorkDone();
                    RemoveLocks();
                    break;
                case MistakeIds.RestoreValveOrder:
                    yield return DoUntilWorkDone();
                    Use("V-103");
                    NotifyRestore();
                    RemoveLocks();
                    Use("V-102");
                    break;
                case MistakeIds.RestoreTools:
                    yield return DoUntilWorkDone();
                    Use("V-103");
                    NotifyRestore();
                    RemoveLocks();
                    Use("DS-101");
                    break;
                case MistakeIds.RestoreBleedOpen:
                    yield return DoUntilWorkDone();
                    PickUpTools();
                    NotifyRestore();
                    RemoveLocks();
                    Use("DS-101");
                    break;
                case MistakeIds.SwitchUnderLoad:
                    WearPpe();
                    Use("DS-101");
                    break;
                case MistakeIds.Deadhead:
                    WearPpe();
                    Use("V-102");
                    break;
                case MistakeIds.PressurizedBleed:
                    WearPpe();
                    Use("V-103");
                    break;
                case MistakeIds.WorkWithoutVerify:
                    yield return DoUntilLockedOut();
                    Use("P-101");
                    break;
                case MistakeIds.LockRemovedEarly:
                    yield return DoUntilLockedOut();
                    Kit.ClearSelection();
                    Remove("DS-101", 2);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(mistakeId), mistakeId, "Error sin escenario");
            }
        }
    }
}
