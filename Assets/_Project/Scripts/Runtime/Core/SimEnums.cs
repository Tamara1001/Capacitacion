namespace LotoSim.Core
{
    public enum DeviceState
    {
        Off = 0,
        On = 1,
        Closed = 2,
        Open = 3
    }

    public enum LotoItemType
    {
        None = 0,
        Padlock = 1,
        Tag = 2,
        ValveLockout = 3
    }

    /// <summary>Protección de manos puesta. No hay un guante que sirva para todo el trabajo.</summary>
    public enum HandPpe
    {
        None = 0,
        Electrical = 1,
        Mechanical = 2
    }

    public enum ToastKind
    {
        Info = 0,
        Success = 1,
        Warning = 2,
        Error = 3
    }

    public enum GameMode
    {
        Guided = 0,
        Assessment = 1
    }

    public enum GameState
    {
        Playing = 0,
        Paused = 1,
        Completed = 2,
        Briefing = 3
    }

    public enum MistakeSeverity
    {
        Minor = 0,
        Critical = 1
    }
}
