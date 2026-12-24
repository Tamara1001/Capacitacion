namespace LotoSim.Procedure
{
    public readonly struct StepStarted
    {
        public readonly int Index;
        public readonly StepDefinition Step;

        public StepStarted(int index, StepDefinition step)
        {
            Index = index;
            Step = step;
        }
    }

    public readonly struct TaskCompleted
    {
        public readonly int StepIndex;
        public readonly int TaskIndex;

        public TaskCompleted(int stepIndex, int taskIndex)
        {
            StepIndex = stepIndex;
            TaskIndex = taskIndex;
        }
    }

    /// <summary>Se deshizo algo ya hecho y el procedimiento volvió a este paso.</summary>
    public readonly struct StepReopened
    {
        public readonly int Index;
        public readonly StepDefinition Step;

        public StepReopened(int index, StepDefinition step)
        {
            Index = index;
            Step = step;
        }
    }

    public readonly struct ProcedureCompleted
    {
        public readonly float ElapsedSeconds;

        public ProcedureCompleted(float elapsedSeconds) => ElapsedSeconds = elapsedSeconds;
    }
}
