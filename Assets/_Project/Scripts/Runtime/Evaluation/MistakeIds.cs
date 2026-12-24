namespace LotoSim.Evaluation
{
    /// <summary>Ids de errores del catálogo que se nombran desde el código (ver PROCEDURE.md).</summary>
    public static class MistakeIds
    {
        public const string PpeMissing = "PPE_MISSING";
        public const string ValveCloseOrder = "VALVE_ORDER";
        public const string TagWithoutLock = "TAG_WITHOUT_LOCK";
        public const string RestoreNoNotify = "RESTORE_NO_NOTIFY";
        public const string RestoreValveOrder = "RESTORE_VALVE_ORDER";
        public const string RestoreTools = "RESTORE_TOOLS";
        public const string RestoreBleedOpen = "RESTORE_BLEED_OPEN";

        public const string SwitchUnderLoad = "SWITCH_UNDER_LOAD";
        public const string Deadhead = "DEADHEAD";
        public const string PressurizedBleed = "PRESSURIZED_BLEED";
        public const string WorkWithoutVerify = "WORK_WITHOUT_VERIFY";
        public const string LockRemovedEarly = "LOCK_REMOVED_EARLY";

        public const string PermitMissing = "PERMIT_MISSING";
        public const string PermitWrong = "PERMIT_WRONG";
        public const string PpeHearing = "PPE_HEARING";
        public const string PpeElectrical = "PPE_ELECTRICAL";
        public const string PpeMechanical = "PPE_MECHANICAL";
        public const string TagWrongData = "TAG_WRONG_DATA";
        public const string SuctionClosedRunning = "SUCTION_CLOSED_RUNNING";
        public const string TesterNotProven = "TESTER_NOT_PROVEN";
        public const string WorkNotReady = "WORK_NOT_READY";
        public const string SealWrongPart = "SEAL_WRONG_PART";
        public const string GuardMissing = "GUARD_MISSING";
    }
}
