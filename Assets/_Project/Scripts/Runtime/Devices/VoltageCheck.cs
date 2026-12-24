namespace LotoSim.Devices
{
    public enum VoltageReading
    {
        /// <summary>El detector respondió en la fuente de prueba: se puede medir.</summary>
        Proven,
        /// <summary>Hay tensión.</summary>
        Live,
        /// <summary>Marca 0 V, pero nadie probó antes que el detector funcione.</summary>
        ZeroUnproven,
        /// <summary>Marca 0 V con el detector probado: falta volver a probarlo.</summary>
        Zero,
        /// <summary>Probar, medir y volver a probar: ausencia de tensión comprobada.</summary>
        Complete
    }

    /// <summary>Secuencia de ausencia de tensión, en C# puro: probar el detector, medir y volver a probarlo.</summary>
    public sealed class VoltageCheck
    {
        private bool _proven;
        private bool _measuredZero;

        public VoltageReading Prove()
        {
            bool complete = _proven && _measuredZero;
            _proven = true;
            _measuredZero = false;
            return complete ? VoltageReading.Complete : VoltageReading.Proven;
        }

        public VoltageReading Measure(bool live)
        {
            _measuredZero = !live && _proven;
            if (live)
                return VoltageReading.Live;
            return _proven ? VoltageReading.Zero : VoltageReading.ZeroUnproven;
        }

        /// <summary>El punto medido cambió: la medición anterior ya no dice nada.</summary>
        public void DiscardMeasurement() => _measuredZero = false;
    }
}
