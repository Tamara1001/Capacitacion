using System;
using LotoSim.Core;
using UnityEngine;

namespace LotoSim.Devices
{
    /// <summary>
    /// Habilitación del trabajo: se consulta en cada acción sobre la bomba, no una sola vez al empezar.
    /// Si falta controlar una energía hay corte a negro; si falta otra cosa, la acción no se realiza.
    /// </summary>
    public static class WorkGate
    {
        /// <summary>Se quiso intervenir la bomba, con o sin habilitación.</summary>
        public const string AttemptSignal = "work.attempt";
        public const string UnsafeSignal = "work.unsafe";
        public const string NotReadySignal = "work.not-ready";

        /// <summary>Lo provee el procedimiento: si ya se puede hacer la tarea. Evita que Devices dependa de Procedure.</summary>
        public static Func<string, bool> IsReadyProvider { get; set; }

        public static bool TryAuthorize(string taskId)
        {
            Signals.Emit(AttemptSignal);
            var isolation = Services.Get<IsolationMonitor>();
            var hazard = isolation != null ? isolation.Hazard : EnergyHazard.Unverified;
            if (hazard != EnergyHazard.None)
            {
                Signals.Emit(UnsafeSignal);
                DangerCut.Show(Explain(hazard));
                return false;
            }
            if (IsReadyProvider != null && !IsReadyProvider(taskId))
            {
                Signals.Emit(NotReadySignal);
                Toasts.Show("La acción no se realizó: el trabajo todavía no está habilitado.", ToastKind.Warning);
                return false;
            }
            return true;
        }

        private static string Explain(EnergyHazard hazard) => hazard switch
        {
            EnergyHazard.Pressure =>
                "Ibas a abrir la bomba con presión adentro. El agua sale con fuerza y arrastra piezas.\n" +
                "Cerrá las válvulas, bloquealas y purgá hasta 0 bar.",
            EnergyHazard.Electrical =>
                "La bomba podía arrancar con tus manos adentro.\nAbrí DS-101 y ponele tu candado.",
            EnergyHazard.Valves =>
                "Cualquiera podía abrir la válvula mientras trabajabas.\nBloqueá las dos.",
            _ =>
                "Parecía seguro, pero no lo comprobaste.\nProbá el arranque, medí la tensión y confirmá 0 bar."
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => IsReadyProvider = null;
    }
}
