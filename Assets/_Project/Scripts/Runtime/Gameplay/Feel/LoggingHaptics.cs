namespace _Project.Feel
{
    /// <summary>Stands in for the motor where there is none and shows what the phone would feel.</summary>
    public sealed class LoggingHaptics : IHapticDevice
    {
        public int PulseCount { get; private set; }

        public HapticKind LastAccent { get; private set; }

        public void Vibrate(HapticKind kind, int milliseconds, float strength)
        {
            PulseCount++;

            // Ticks come ten times per second: logging them would bury everything else.
            if (kind == HapticKind.Tick)
            {
                return;
            }

            LastAccent = kind;
            MyToolkit.LoggingSystem.Log($"[haptics] {kind} {milliseconds} ms, strength {strength:0.00}");
        }
    }
}
