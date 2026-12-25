using System.Collections;
using UnityEngine;

namespace LotoSim.Core
{
    /// <summary>Animaciones simples de transform sin dependencias externas.</summary>
    public static class Tween
    {
        public static Coroutine RotateLocal(MonoBehaviour host, Transform target, Quaternion to, float duration)
        {
            return host.StartCoroutine(RotateRoutine(target, to, duration));
        }

        private static IEnumerator RotateRoutine(Transform target, Quaternion to, float duration)
        {
            var from = target.localRotation;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                target.localRotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0f, 1f, t / duration));
                yield return null;
            }
            target.localRotation = to;
        }

        /// <summary>Lleva una pieza a otro lugar. <paramref name="lift"/>: cuánto se levanta a mitad de camino (m).</summary>
        public static Coroutine MoveLocal(MonoBehaviour host, Transform target, Vector3 to, Quaternion toRotation, float duration, float lift = 0f)
        {
            return host.StartCoroutine(MoveRoutine(target, to, toRotation, duration, lift));
        }

        private static IEnumerator MoveRoutine(Transform target, Vector3 to, Quaternion toRotation, float duration, float lift)
        {
            var from = target.localPosition;
            var fromRotation = target.localRotation;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / duration);
                target.localPosition = Vector3.Lerp(from, to, k) + Vector3.up * (lift * Mathf.Sin(k * Mathf.PI));
                target.localRotation = Quaternion.Slerp(fromRotation, toRotation, k);
                yield return null;
            }
            target.localPosition = to;
            target.localRotation = toRotation;
        }
    }
}
