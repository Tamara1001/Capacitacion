using LotoSim.Core;
using UnityEngine;

namespace LotoSim.Interaction
{
    public readonly struct HandPpeChanged
    {
        public readonly HandPpe Worn;

        public HandPpeChanged(HandPpe worn) => Worn = worn;
    }

    /// <summary>
    /// Guantes que lleva puestos el técnico. Los conjuntos se toman del locker y se cambian según la tarea:
    /// el eléctrico para maniobrar y medir, el mecánico para válvulas, purga y sello.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HandProtection : MonoBehaviour
    {
        public const string ElectricalFlag = "ppe.kit.electrical";
        public const string MechanicalFlag = "ppe.kit.mechanical";

        public HandPpe Worn { get; private set; }

        public static bool Owns(HandPpe kind) => kind switch
        {
            HandPpe.Electrical => Signals.HasFlag(ElectricalFlag),
            HandPpe.Mechanical => Signals.HasFlag(MechanicalFlag),
            _ => true
        };

        public static string Name(HandPpe kind) => kind switch
        {
            HandPpe.Electrical => "EPP eléctrico",
            HandPpe.Mechanical => "Guantes mecánicos",
            _ => "Manos sin guantes"
        };

        private void Awake() => Services.Register(this);

        private void OnDestroy() => Services.Unregister(this);

        private void OnEnable() => SimEvents.Subscribe<FlagRaised>(OnFlagRaised);

        private void OnDisable() => SimEvents.Unsubscribe<FlagRaised>(OnFlagRaised);

        /// <summary>Pasa al otro conjunto que ya se haya tomado; con uno solo, lo pone o lo saca.</summary>
        public void Cycle()
        {
            var next = Worn;
            do
            {
                next = (HandPpe)(((int)next + 1) % 3);
            } while (next != Worn && !Owns(next));
            if (next == Worn)
            {
                Toasts.Show(SessionContext.IsGuided ? "Los guantes están en el locker de EPP." : "No tenés guantes.");
                return;
            }
            Wear(next);
        }

        public void Wear(HandPpe kind)
        {
            if (kind == Worn || !Owns(kind))
                return;
            Worn = kind;
            SimEvents.Publish(new HandPpeChanged(kind));
        }

        // Lo primero que se toma queda puesto; el segundo conjunto se guarda hasta que haga falta.
        private void OnFlagRaised(FlagRaised evt)
        {
            if (Worn != HandPpe.None)
                return;
            if (evt.Key == ElectricalFlag)
                Wear(HandPpe.Electrical);
            else if (evt.Key == MechanicalFlag)
                Wear(HandPpe.Mechanical);
        }
    }
}
