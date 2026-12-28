namespace _Project.Feel
{
    /// <summary>
    /// Decides when the phone may buzz. A stream of soft ticks follows the intake; accents mute the ticks for a
    /// moment so a hit reads on its own; pulses never come closer than the motor can separate.
    /// </summary>
    public sealed class HapticScheduler
    {
        public const float MinSpacing = 0.05f;
        public const float SilenceAfterAccent = 0.08f;
        public const float IntakeThreshold = 0.05f;

        private const float SlowTick = 0.12f;
        private const float FastTick = 0.055f;
        private const float Forever = 1000f;

        // Steps like 0.05 + 0.05 + ... land a hair below the limit.
        private const float Epsilon = 1e-4f;

        private readonly IHapticDevice _device;
        private HapticKind _pending;
        private float _sincePulse = Forever;
        private float _sinceAccent = Forever;

        public HapticScheduler(IHapticDevice device) => _device = device;

        public bool Enabled { get; set; } = true;

        public void Request(HapticKind kind)
        {
            if (kind > _pending)
            {
                _pending = kind;
            }
        }

        public void Tick(float dt, float intake)
        {
            _sincePulse += dt;
            _sinceAccent += dt;

            if (_sincePulse + Epsilon < MinSpacing)
            {
                return;
            }

            if (_pending > HapticKind.Tick)
            {
                Play(_pending);
                _sinceAccent = 0f;
                _pending = HapticKind.None;
                return;
            }

            float interval = SlowTick + (FastTick - SlowTick) * intake;
            bool tickIsDue = intake > IntakeThreshold && _sincePulse + Epsilon >= interval;

            if (tickIsDue && _sinceAccent + Epsilon >= SilenceAfterAccent)
            {
                Pulse(HapticKind.Tick, 10, 0.15f + 0.35f * intake);
            }
        }

        private void Play(HapticKind kind)
        {
            switch (kind)
            {
                case HapticKind.Light:
                    Pulse(kind, 14, 0.4f);
                    break;
                case HapticKind.Medium:
                    Pulse(kind, 22, 0.6f);
                    break;
                case HapticKind.Success:
                    Pulse(kind, 35, 0.7f);
                    break;
                case HapticKind.Heavy:
                    Pulse(kind, 40, 0.85f);
                    break;
                case HapticKind.Error:
                    Pulse(kind, 90, 1f);
                    break;
            }
        }

        private void Pulse(HapticKind kind, int milliseconds, float strength)
        {
            _sincePulse = 0f;

            if (Enabled)
            {
                _device.Vibrate(kind, milliseconds, strength);
            }
        }
    }
}
