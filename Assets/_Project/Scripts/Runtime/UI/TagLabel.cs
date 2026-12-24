using LotoSim.Core;
using LotoSim.Interaction;
using TMPro;
using UnityEngine;

namespace LotoSim.UI
{
    /// <summary>Datos de la etiqueta LOTO: responsable y lo que la persona completó al preparar el kit.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class TagLabel : MonoBehaviour
    {
        public const string EquipmentKey = "tag.equipment";
        public const string ReasonKey = "tag.reason";
        public const string OrderKey = "tag.order";

        private void OnEnable() =>
            GetComponent<TMP_Text>().text =
                $"{SessionContext.TraineeName}\n{FormSession.Answer(EquipmentKey)} · {FormSession.Answer(OrderKey)}\n{FormSession.Answer(ReasonKey)}";
    }
}
