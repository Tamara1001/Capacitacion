using System.Collections.Generic;
using LotoSim.Core;
using LotoSim.Devices;
using LotoSim.Evaluation;
using LotoSim.Interaction;
using LotoSim.Procedure;
using UnityEditor;
using UnityEngine;
using C = LotoSim.Procedure.TaskCondition;

namespace LotoSim.Editor
{
    /// <summary>
    /// Genera (o regenera) los assets del procedimiento LOTO de la P-101 a partir del guion
    /// de .agents/PROCEDURE.md (formularios, pasos, diálogos y errores). Idempotente: conserva los GUIDs de los assets existentes.
    /// </summary>
    public static class ProcedureDataBuilder
    {
        public const string ProcedurePath = "Assets/_Project/Data/Procedures/PROC_LOTO_P101.asset";
        private const string StepsFolder = "Assets/_Project/Data/Steps/";
        private const string DialoguesFolder = "Assets/_Project/Data/Dialogues/";

        private const string FormsFolder = "Assets/_Project/Data/Forms/";

        public const string DialogueNotifyStop = "DLG_NotifyStop";
        public const string DialogueDuringWork = "DLG_DuringWork";
        public const string DialogueNotifyRestore = "DLG_NotifyRestore";
        public const string DialogueClosePermit = "DLG_ClosePermit";
        public const string DialogueOperatorIdle = "DLG_OperatorIdle";

        public const string FormPermit = "FORM_Permit";
        public const string FormTags = "FORM_Tags";

        private const string WorkDone = PumpCasing.MaintenanceDoneFlag;
        private const string Always = TaskDefinition.HoldAlways;

        [MenuItem("LotoSim/Datos/Regenerar procedimiento P-101", priority = 20)]
        public static ProcedureDefinition Build()
        {
            BuildDialogues();
            BuildForms();
            BuildMistakes();
            var steps = new List<StepDefinition>
            {
                Step("S0_PPE", "S0", "Permiso de trabajo y EPP",
                    "Revisá y firmá el permiso de trabajo. Después equipate en el locker.",
                    false,
                    Task("S0.permit", "Completar y firmar el permiso de trabajo", "WORK-ORDER", C.Flag("permit.signed")),
                    Task("S0.helmet", "Ponerse el casco", "PPE-HELMET", C.Flag("ppe.helmet")),
                    Task("S0.glasses", "Ponerse los anteojos de seguridad", "PPE-GLASSES", C.Flag("ppe.glasses")),
                    Task("S0.hearing", "Ponerse el protector auditivo", "PPE-EARMUFFS", C.Flag("ppe.hearing")),
                    Task("S0.hands", "Tomar el EPP eléctrico y los guantes mecánicos", "PPE-GLOVES,PPE-MECH-GLOVES",
                        C.Flag(HandProtection.ElectricalFlag), C.Flag(HandProtection.MechanicalFlag))),

                Step("S1_Prepare", "S1", "Identificar las energías y preparar el bloqueo",
                    "Ubicá cada fuente de energía de la P-101 por su rótulo blanco y prepará los candados y las etiquetas.",
                    false,
                    Task("S1.ds101", "Identificar el seccionador DS-101 en el tablero", "PLATE-DS-101", C.Flag("identify.DS-101")),
                    Task("S1.valves", "Identificar las válvulas V-101 y V-102", "PLATE-V-101,PLATE-V-102",
                        C.Flag("identify.V-101"), C.Flag("identify.V-102")),
                    Task("S1.bleed", "Identificar la purga V-103", "PLATE-V-103", C.Flag("identify.V-103")),
                    Task("S1.kit", "Tomar el kit LOTO de la estación de bloqueo", "LOTO-STATION", C.Flag(LotoStation.KitCollectedFlag)),
                    Task("S1.tags", "Completar los datos de las etiquetas", "LOTO-STATION", C.Flag(LotoSocket.TagsFilledFlag))),

                Step("S2_Notify", "S2", "Comunicar y detener",
                    "Avisá al operador que la bomba queda fuera de servicio y detenela con STOP.",
                    true,
                    Task("S2.notify", "Avisar al operador", "OPERATOR", C.Flag("notify.stop")),
                    Hold(WorkDone, "S2.stop", "Detener la bomba con STOP en CS-101", "CS-101", C.PumpStopped())),

                Step("S3_Electrical", "S3", "Energía eléctrica: aislar, bloquear y comprobar",
                    "Con el EPP eléctrico (G cambia los guantes), abrí DS-101, bloquealo y comprobá que no quedó tensión.",
                    true,
                    Task("S3.ppe", "Ponerse el EPP eléctrico (G)", "", C.WearsHands(HandPpe.Electrical)),
                    Hold(WorkDone, "S3.off", "Bajar DS-101 a OFF (mantené apretado)", "DS-101", C.DeviceIs("DS-101", DeviceState.Off)),
                    Hold(WorkDone, "S3.lock", "Colocar candado y etiqueta en DS-101 (1 y 2)", "DS-101",
                        C.SocketHas("DS-101", LotoItemType.Padlock), C.SocketHas("DS-101", LotoItemType.Tag)),
                    Hold(WorkDone, "S3.lever", "Con la mano vacía (R), probar que la palanca no se mueve", "DS-101",
                        C.CheckValid(IsolationMonitor.Lever("DS-101"))),
                    Hold(WorkDone, "S3.tryout", "Prueba de arranque: presionar START", "CS-101", C.CheckValid(IsolationMonitor.Tryout)),
                    Hold(WorkDone, "S3.reset", "Volver el mando a STOP", "CS-101", C.CheckValid(IsolationMonitor.TryoutReset)),
                    Hold(WorkDone, "S3.voltage", "Probar el detector, medir en los bornes y volver a probarlo", "TEST-SOURCE,TERMINALS-DS-101",
                        C.CheckValid(IsolationMonitor.Voltage))),

                Step("S4_Hydraulic", "S4", "Energía hidráulica: aislar y bloquear",
                    "Cambiate a los guantes mecánicos (G). Cerrá la descarga, después la succión, y bloqueá las dos.",
                    false,
                    Task("S4.ppe", "Ponerse los guantes mecánicos (G)", "", C.WearsHands(HandPpe.Mechanical)),
                    Hold(WorkDone, "S4.v102", "Cerrar la descarga V-102", "V-102", C.DeviceIs("V-102", DeviceState.Closed)),
                    Hold(WorkDone, "S4.v101", "Cerrar la succión V-101", "V-101", C.DeviceIs("V-101", DeviceState.Closed)),
                    Hold(WorkDone, "S4.lock", "Bloqueo, candado y etiqueta en las dos (3, 1 y 2)", "V-101,V-102",
                        C.SocketHas("V-102", LotoItemType.ValveLockout), C.SocketHas("V-102", LotoItemType.Padlock),
                        C.SocketHas("V-102", LotoItemType.Tag),
                        C.SocketHas("V-101", LotoItemType.ValveLockout), C.SocketHas("V-101", LotoItemType.Padlock),
                        C.SocketHas("V-101", LotoItemType.Tag)),
                    Hold(WorkDone, "S4.lever", "Probar que las dos palancas no se mueven", "V-101,V-102",
                        C.CheckValid(IsolationMonitor.Lever("V-101")), C.CheckValid(IsolationMonitor.Lever("V-102")))),

                Step("S5_Stored", "S5", "Energía almacenada: liberar la presión",
                    "Entre las válvulas quedó presión atrapada. Abrí la purga y comprobá que no queda nada.",
                    true,
                    Hold(WorkDone, "S5.bleed", "Abrir la purga V-103", "V-103", C.DeviceIs("V-103", DeviceState.Open)),
                    Hold(WorkDone, "S5.gauge", "Leer el manómetro PI-101 en 0 bar", "PI-101", C.CheckValid(IsolationMonitor.PressureZero)),
                    Hold(WorkDone, "S5.dry", "Mirar la salida de la purga: ya no sale agua", "BLEED-OUTLET", C.CheckValid(IsolationMonitor.BleedDry))),

                Step("S6_Work", "S6", "Habilitar el trabajo y cambiar el sello",
                    "Delimitá la zona, firmá el registro de bloqueo en la tablet (Tab) y cambiá el sello.",
                    true,
                    Task("S6.zone", "Delimitar la zona con la cadena", "ZONE-CHAIN", C.Flag(ZoneChain.PlacedFlag)),
                    Hold(WorkDone, "S6.register", "Firmar el registro de bloqueo (Tab, 2, 4)", "", C.CheckValid(IsolationMonitor.Register)),
                    Task("S6.guard", "Retirar el protector del acoplamiento", CouplingGuard.Id, C.Flag(CouplingGuard.RemovedFlag)),
                    Task("S6.open", "Aflojar los pernos y abrir la carcasa", "P-101", C.Flag(PumpCasing.OpenFlag)),
                    Task("S6.replace", "Colocar el sello nuevo: código SM-35", "SEAL-SM-35,SEAL-SM-38", C.Flag(PumpCasing.ReplacedFlag)),
                    Task("S6.close", "Cerrar la carcasa y girar el eje a mano", "P-101", C.Flag(WorkDone))),

                Step("S7_Ready", "S7", "Dejar el equipo listo",
                    "Antes de sacar un solo candado, dejá la bomba completa y el área libre.",
                    true,
                    Hold(Always, "S7.guard", "Volver a colocar el protector del acoplamiento", CouplingGuard.Id,
                        C.DeviceIs(CouplingGuard.Id, DeviceState.Closed)),
                    Task("S7.tools", "Recoger las herramientas y el sello usado", "TOOL-WRENCH,TOOL-SCREWDRIVER,TOOL-OLD-SEAL",
                        C.Flag("tool.wrench"), C.Flag("tool.screwdriver"), C.Flag("tool.old-seal")),
                    Hold(Always, "S7.bleed", "Cerrar la purga V-103", "V-103", C.DeviceIs("V-103", DeviceState.Closed)),
                    Task("S7.notify", "Avisar al operador que se aleje", "OPERATOR", C.Flag("notify.restore"))),

                Step("S8_Restore", "S8", "Restablecer y entregar",
                    "Retirá tus bloqueos (mantené apretado), volvé a llenar la bomba y ponela en marcha. Al final cerrá el permiso.",
                    true,
                    Hold(Always, "S8.unlockValves", "Retirar los bloqueos de V-101 y V-102", "V-101,V-102",
                        C.SocketEmpty("V-101"), C.SocketEmpty("V-102")),
                    Hold(Always, "S8.v101", "Abrir la succión V-101", "V-101", C.DeviceIs("V-101", DeviceState.Open)),
                    Task("S8.leak", "Mirar el sello nuevo: no gotea", "P-101", C.Flag(PumpCasing.SealCheckedFlag)),
                    Hold(Always, "S8.v102", "Abrir la descarga V-102", "V-102", C.DeviceIs("V-102", DeviceState.Open)),
                    Hold(Always, "S8.unlockSwitch", "Con el EPP eléctrico, retirar etiqueta y candado de DS-101", "DS-101", C.SocketEmpty("DS-101")),
                    Hold(Always, "S8.on", "Subir DS-101 a ON", "DS-101", C.DeviceIs("DS-101", DeviceState.On)),
                    Hold(Always, "S8.start", "Arrancar la bomba con START", "CS-101", C.PumpRunning()),
                    Task("S8.run", "Comprobar unos 4 bar en PI-101 y el sello sin goteo", "PI-101,P-101",
                        C.Flag(PressureGauge.RunGaugeFlag), C.Flag(PumpCasing.RunSealFlag)),
                    Task("S8.kit", "Retirar la cadena y devolver el kit", "ZONE-CHAIN,LOTO-STATION",
                        C.Flag(LotoStation.KitReturnedFlag), C.Flag(ZoneChain.RemovedFlag)),
                    Task("S8.close", "Entregar la bomba al operador y cerrar el permiso", "OPERATOR", C.Flag("permit.closed")))
            };

            var procedure = LoadOrCreate<ProcedureDefinition>(ProcedurePath);
            procedure.EditorInitialize("LOTO — Bomba centrífuga P-101", steps);
            EditorUtility.SetDirty(procedure);
            AssetDatabase.SaveAssets();
            Debug.Log($"[LotoSim] Procedimiento regenerado: {steps.Count} pasos");
            return procedure;
        }

        public static DialogueDefinition LoadDialogue(string name) =>
            AssetDatabase.LoadAssetAtPath<DialogueDefinition>($"{DialoguesFolder}{name}.asset");

        public static FormDefinition LoadForm(string name) =>
            AssetDatabase.LoadAssetAtPath<FormDefinition>($"{FormsFolder}{name}.asset");

        private static void BuildDialogues()
        {
            const string wrongStop = "dialogue.wrong." + DialogueNotifyStop;
            const string wrongRestore = "dialogue.wrong." + DialogueNotifyRestore;

            Dialogue(DialogueNotifyStop, "Hola. ¿Venís por la P-101?", wrongStop,
                new DialogueOption("Voy a revisarla un segundo, vos seguí normal.", false, null,
                    "¿Pero la vas a parar o no? Necesito saberlo."),
                new DialogueOption("Sí. Voy a bloquear la P-101 para cambiar el sello. Queda fuera de servicio hasta que yo te avise.",
                    true, "notify.stop", "Listo, paso la producción a la otra línea. Podés pararla."),
                new DialogueOption("Apagá todo el sector, voy a trabajar.", false, null,
                    "No puedo parar todo. ¿Qué equipo necesitás?"));

            Dialogue(DialogueDuringWork, "¿Falta mucho? Me la están pidiendo.", wrongStop,
                new DialogueOption("Sigue bloqueada. Te aviso yo cuando esté lista.", true, null, "Dale, no toco nada."),
                new DialogueOption("Si te apuran, sacá mi candado y arrancala.", false, null,
                    "No, el candado es tuyo. Nadie más lo saca."));

            Dialogue(DialogueNotifyRestore, "¿Terminaste con la P-101?", wrongRestore,
                new DialogueOption("Terminé. Voy a sacar mis bloqueos y a arrancarla. Alejate del equipo, por favor.",
                    true, "notify.restore", "Perfecto, me corro detrás de la línea."),
                new DialogueOption("Ya está, arrancala vos cuando quieras.", false, null,
                    "Los candados son tuyos: los sacás vos."),
                new DialogueOption("No hace falta que te muevas, es un segundo.", false, null,
                    "Prefiero correrme. ¿La vas a arrancar?"));

            Dialogue(DialogueClosePermit, "La veo andando. ¿Me la entregás?", wrongRestore,
                new DialogueOption("Sí. Sello cambiado, sin pérdidas, bloqueos retirados y zona libre. Cerramos el permiso.",
                    true, "permit.closed", "Recibida. Buen trabajo."),
                new DialogueOption("Sí, después hacemos los papeles.", false, null,
                    "Cerremos el permiso ahora, así queda asentado."));

            Dialogue(DialogueOperatorIdle, "Todo tranquilo por acá. Avisame si vas a intervenir algún equipo.", null,
                new DialogueOption("Dale, gracias.", true, null, null));
        }

        private static void Dialogue(string name, string line, string wrongSignal, params DialogueOption[] options)
        {
            var dialogue = LoadOrCreate<DialogueDefinition>($"{DialoguesFolder}{name}.asset");
            dialogue.EditorInitialize("Operador", line, new List<DialogueOption>(options), wrongSignal);
            EditorUtility.SetDirty(dialogue);
        }

        private static void BuildForms()
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Project/Data/Forms"))
                AssetDatabase.CreateFolder("Assets/_Project/Data", "Forms");

            Form(FormPermit, "Permiso de trabajo · OT-0427", "permit.signed", "permit.wrong", "Permiso firmado.",
                Field("permit.equipment",
                    "Reemplazo del sello mecánico (código SM-35) de la bomba centrífuga de agua de proceso.\n¿Qué equipo se interviene?",
                    false, "El permiso no coincide: la orden OT-0427 es para la bomba P-101.", new[] { 0 },
                    "Bomba P-101", "Bomba P-102", "Compresor C-201"),
                Field("permit.energies", "¿Qué energías hay que controlar? Marcá todas y firmá con un click.",
                    true, "Las energías no coinciden: la P-101 tiene eléctrica, hidráulica y presión residual.", new[] { 0, 2, 3 },
                    "Eléctrica", "Neumática", "Hidráulica", "Presión residual", "Térmica"));

            Form(FormTags, "Etiqueta · PELIGRO — PROHIBIDO MANIOBRAR", LotoSocket.TagsFilledFlag, "tags.wrong",
                "Etiquetas listas. Elegí los dispositivos con 1, 2 y 3.",
                Field(UI.TagLabel.EquipmentKey, "¿Qué equipo queda bloqueado?", false,
                    "El equipo de la etiqueta tiene que ser la P-101.", new[] { 1 }, "P-102", "P-101", "C-201"),
                Field(UI.TagLabel.ReasonKey, "¿Por qué está bloqueado?", false,
                    "El motivo es el de la orden: cambio de sello mecánico.", new[] { 0 },
                    "Cambio de sello mecánico", "Limpieza", "Fuera de servicio"),
                Field(UI.TagLabel.OrderKey, "¿Con qué orden de trabajo?", false,
                    "Revisá el número: la orden es la OT-0427.", new[] { 1 }, "OT-0472", "OT-0427"));
        }

        private static FormField Field(string key, string question, bool multiple, string correction, int[] correct,
            params string[] options) =>
            new(key, question, multiple, new List<string>(options), new List<int>(correct), correction);

        private static void Form(string name, string title, string doneFlag, string wrongSignal, string doneMessage,
            params FormField[] fields)
        {
            var form = LoadOrCreate<FormDefinition>($"{FormsFolder}{name}.asset");
            form.EditorInitialize(title, doneFlag, wrongSignal, doneMessage, new List<FormField>(fields));
            EditorUtility.SetDirty(form);
        }

        private static StepDefinition Step(string file, string id, string title, string description, bool ordered,
            params TaskDefinition[] tasks)
        {
            var step = LoadOrCreate<StepDefinition>($"{StepsFolder}STEP_{file}.asset");
            step.EditorInitialize(id, title, description, ordered, new List<TaskDefinition>(tasks));
            EditorUtility.SetDirty(step);
            return step;
        }

        /// <param name="highlightIds">Ids a resaltar separados por coma.</param>
        private static TaskDefinition Task(string id, string description, string highlightIds, params TaskCondition[] conditions) =>
            new(id, description, conditions, HighlightIds(highlightIds));

        /// <summary>Tarea que tiene que seguir cumpliéndose hasta el flag indicado: si se deshace antes, se reabre.</summary>
        private static TaskDefinition Hold(string untilFlag, string id, string description, string highlightIds, params TaskCondition[] conditions) =>
            new(id, description, conditions, HighlightIds(highlightIds), untilFlag);

        private static string[] HighlightIds(string ids) =>
            string.IsNullOrEmpty(ids) ? new string[0] : ids.Split(',');

        public const string MistakeCatalogPath = "Assets/_Project/Data/Mistakes/MISTAKES_P101.asset";

        [MenuItem("LotoSim/Datos/Regenerar catálogo de errores", priority = 21)]
        public static MistakeCatalog BuildMistakes()
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Project/Data/Mistakes"))
                AssetDatabase.CreateFolder("Assets/_Project/Data", "Mistakes");

            const MistakeSeverity minor = MistakeSeverity.Minor;
            const MistakeSeverity critical = MistakeSeverity.Critical;
            var mistakes = new List<MistakeDefinition>
            {
                new(MistakeIds.PermitMissing, critical, "Trabajo sin permiso",
                    "Empezaste sin permiso de trabajo. El permiso confirma qué equipo se interviene, con qué riesgos y quién responde.",
                    reactionGuided: "Pará, ¿tenés el permiso firmado?", reactionAssessment: "¿Todo en orden para empezar?"),
                new(MistakeIds.PermitWrong, minor, "Permiso mal completado",
                    "El permiso no coincide con la tarea: la P-101 tiene energía eléctrica, hidráulica y presión residual.", "permit.wrong"),

                new("PPE_CAP", minor, "EPP inadecuado: gorra",
                    "Una gorra no protege contra impactos. El casco de seguridad es obligatorio.", "ppe.wrong.cap"),
                new("PPE_CLOTH_GLOVES", minor, "EPP inadecuado: guantes de tela",
                    "Los guantes de tela no aíslan la electricidad ni resisten cortes. Usá los aislantes en el tablero y los mecánicos en la bomba.",
                    "ppe.wrong.cloth-gloves"),
                new("PPE_HEADPHONES", minor, "Distracción: auriculares de música",
                    "Los auriculares de música no protegen del ruido y tapan avisos y alarmas. Usá el protector auditivo.", "ppe.wrong.headphones"),
                new(MistakeIds.PpeMissing, critical, "Sin casco o sin anteojos",
                    "Operaste el equipo sin casco o sin anteojos. Son obligatorios durante toda la tarea.",
                    reactionGuided: "¡Eh! Así no. Te falta protección.", reactionAssessment: "¿Seguro que estás listo para eso?"),
                new(MistakeIds.PpeElectrical, critical, "Sin EPP eléctrico en el tablero",
                    "En el tablero se trabaja con guantes aislantes y protector facial, sobre la alfombra aislante.",
                    reactionGuided: "¡Eh! Así no. Te falta protección.", reactionAssessment: "¿Seguro que estás listo para eso?"),
                new(MistakeIds.PpeMechanical, minor, "Guantes inadecuados para la parte mecánica",
                    "Para la parte mecánica van los guantes mecánicos. Los aislantes se dañan con filos y grasa, y dejan de proteger."),
                new(MistakeIds.PpeHearing, minor, "Sin protector auditivo",
                    "Junto a la bomba en marcha se usa protector auditivo."),

                new("ID_WRONG_DS100", minor, "Fuente mal identificada (DS-100)",
                    "DS-100 alimenta al compresor C-201, no a la P-101. Verificá siempre el rótulo.", "identify.wrong.DS-100"),
                new("ID_WRONG_DS102", minor, "Fuente mal identificada (DS-102)",
                    "DS-102 alimenta a la ventilación, no a la P-101. Verificá siempre el rótulo.", "identify.wrong.DS-102"),
                new(MistakeIds.TagWrongData, minor, "Etiqueta con datos equivocados",
                    "La etiqueta tiene que decir quién responde, qué equipo es y por qué está bloqueado.", "tags.wrong"),
                new("NOTIFY_WRONG", minor, "Comunicación incompleta al operador",
                    "Hay que avisar qué equipo se interviene, por qué y que queda fuera de servicio.", $"dialogue.wrong.{DialogueNotifyStop}", true),
                new("NOTIFY_RESTORE_WRONG", minor, "Restablecimiento mal comunicado",
                    "El responsable avisa al personal, comprueba que se haya alejado y restablece el equipo.",
                    $"dialogue.wrong.{DialogueNotifyRestore}", true),

                new(MistakeIds.SwitchUnderLoad, critical, "Corte del seccionador bajo carga",
                    "El seccionador no se abre con el equipo en marcha: primero se detiene con STOP.", countsRepeats: true,
                    reactionGuided: "¡Eso hizo chispa! Primero parala con STOP.", reactionAssessment: "¡Epa! ¿Qué fue eso?"),
                new(MistakeIds.SuctionClosedRunning, critical, "Bomba en marcha sin succión",
                    "Sin succión la bomba trabaja en seco: cavita, se recalienta y rompe el sello.", countsRepeats: true,
                    reactionGuided: "Escuchá cómo suena: está trabajando ahogada.", reactionAssessment: "Suena raro la bomba."),
                new(MistakeIds.Deadhead, minor, "Bomba en marcha con la descarga cerrada",
                    "La bomba siguió en marcha con la descarga cerrada. Es aceptable unos segundos al parar o arrancar; más tiempo la recalienta.",
                    countsRepeats: true,
                    reactionGuided: "Escuchá cómo suena: está trabajando ahogada.", reactionAssessment: "Suena raro la bomba."),
                new(MistakeIds.ValveCloseOrder, minor, "Orden de cierre de válvulas incorrecto",
                    "Cerrá primero la descarga y después la succión: así la bomba no queda expuesta a la presión de la línea de descarga.",
                    countsRepeats: true),
                new(MistakeIds.TagWithoutLock, minor, "Etiqueta sin candado",
                    "La etiqueta avisa, pero no impide mover el mando. Si el punto admite candado, va primero el candado.", countsRepeats: true),
                new(MistakeIds.TesterNotProven, minor, "Medición con el detector sin probar",
                    "Un detector roto también marca 0. Probalo antes y después de medir.", VoltageTester.NotProvenSignal, true),
                new(MistakeIds.PressurizedBleed, critical, "Purga abierta con la línea presurizada",
                    "Abriste la purga sin aislar: con una válvula abierta o la bomba en marcha, descarga sin control.", countsRepeats: true,
                    reactionGuided: "¡Cerrá eso! La línea todavía tiene presión.", reactionAssessment: "¡Está saliendo agua!"),

                new(MistakeIds.WorkWithoutVerify, critical, "Trabajo sin controlar las energías",
                    "Quisiste intervenir sin estar seguro de que no había energía. Bloqueá, liberá la presión, probá el arranque y medí la tensión.",
                    WorkGate.UnsafeSignal, true,
                    "Frená. Antes de abrirla, comprobá que no quedó energía.", "¿Estás seguro de abrirla?"),
                new(MistakeIds.WorkNotReady, minor, "Trabajo sin habilitar",
                    "Las energías están controladas, pero falta un paso para habilitar el trabajo.", WorkGate.NotReadySignal, true),
                new(MistakeIds.SealWrongPart, minor, "Sello equivocado",
                    "Ese sello no es el de la orden de trabajo. Verificá el código antes de montarlo.", SealPart.WrongSignal, true),
                new(MistakeIds.LockRemovedEarly, critical, "Bloqueo retirado antes de terminar el trabajo",
                    "Los candados se retiran sólo cuando el trabajo terminó y el área es segura.",
                    reactionGuided: "¿Ya terminaste? Si no, dejá el candado.", reactionAssessment: "¿Ya terminaste?"),

                new(MistakeIds.RestoreNoNotify, critical, "Bloqueos retirados sin avisar",
                    "Sacaste bloqueos sin avisar. Puede haber alguien junto a la bomba que la cree fuera de servicio.",
                    reactionGuided: "¡Avisame antes! Estoy al lado de la bomba.", reactionAssessment: "¡Uy! No sabía que ya la soltabas."),
                new(MistakeIds.RestoreValveOrder, minor, "Orden de apertura de válvulas incorrecto",
                    "Al restablecer se abre primero la succión (V-101) y después la descarga (V-102).", countsRepeats: true),
                new(MistakeIds.RestoreTools, minor, "Equipo energizado con cosas en el área",
                    "Antes de energizar, el área tiene que quedar libre de herramientas y materiales."),
                new(MistakeIds.RestoreBleedOpen, minor, "Bomba restablecida con la purga abierta",
                    "Cerrá la purga V-103 antes de volver a llenar la bomba."),
                new(MistakeIds.GuardMissing, critical, "Arranque sin el protector del acoplamiento",
                    "Ibas a arrancar con el acoplamiento descubierto. Las protecciones se colocan antes de energizar.",
                    ControlStation.StartUnguardedSignal, true,
                    "Te falta poner el protector.", "Mirala bien antes de arrancar."),
            };

            var catalog = LoadOrCreate<MistakeCatalog>(MistakeCatalogPath);
            catalog.EditorInitialize(mistakes);
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            return catalog;
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
