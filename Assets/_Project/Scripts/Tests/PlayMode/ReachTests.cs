using System.Collections;
using System.Collections.Generic;
using LotoSim.Interaction;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LotoSim.Tests
{
    /// <summary>
    /// Los demás tests usan los objetos directamente. Éste comprueba que una persona los pueda apuntar:
    /// que haya dónde pararse, a la distancia permitida y sin otro objeto adelante.
    /// </summary>
    public class ReachTests : PumpRoomTestBase
    {
        private const float EyeHeight = 1.65f;
        private const float BodyRadius = 0.3f;
        private const float GridStep = 0.25f;

        [UnityTest]
        public IEnumerator ProcedureObjects_AtStart_CanBeAimedAt()
        {
            yield return null;
            AssertAllReachable();
        }

        [UnityTest]
        public IEnumerator ProcedureObjects_AfterWork_CanBeAimedAt()
        {
            yield return DoUntilWorkDone();
            yield return new WaitForSeconds(4f); // el operador se acerca
            AssertAllReachable("TOOL-WRENCH", "TOOL-SCREWDRIVER", "TOOL-OLD-SEAL");
        }

        private void AssertAllReachable(params string[] mustExist)
        {
            Physics.SyncTransforms();
            float reach = Object.FindFirstObjectByType<DesktopInteractor>().Reach;
            var spots = StandingSpots();
            var blocked = new List<string>();
            foreach (var id in Ids())
            {
                var target = GameObject.Find(id);
                if (target == null)
                {
                    CollectionAssert.DoesNotContain(mustExist, id);
                    continue;
                }
                if (!CanAim(target.transform, spots, reach))
                    blocked.Add(id);
            }
            Assert.IsEmpty(blocked, "No se pueden apuntar: " + string.Join(", ", blocked));
        }

        private IEnumerable<string> Ids()
        {
            var ids = new HashSet<string>();
            foreach (var step in Runner.Procedure.Steps)
            {
                foreach (var task in step.Tasks)
                    ids.UnionWith(task.HighlightIds);
            }
            return ids;
        }

        private static List<Vector3> StandingSpots()
        {
            var spots = new List<Vector3>();
            for (float x = -5.5f; x <= 5.5f; x += GridStep)
            {
                for (float z = -4.25f; z <= 4.25f; z += GridStep)
                {
                    var feet = new Vector3(x, BodyRadius + 0.05f, z);
                    if (!Physics.CheckCapsule(feet, new Vector3(x, 1.5f, z), BodyRadius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                        spots.Add(new Vector3(x, EyeHeight, z));
                }
            }
            return spots;
        }

        private static bool CanAim(Transform target, List<Vector3> spots, float reach)
        {
            foreach (var collider in target.GetComponentsInChildren<Collider>())
            {
                var center = collider.bounds.center;
                foreach (var eye in spots)
                {
                    if (!Physics.Raycast(eye, center - eye, out var hit, reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                        continue;
                    if (hit.collider.GetComponentInParent<IInteractable>() is Component found && found.transform.IsChildOf(target))
                        return true;
                }
            }
            return false;
        }
    }
}
