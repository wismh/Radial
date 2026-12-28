using UnityEngine;

namespace _Project.Feel
{
    /// <summary>Shake and zoom that are added to the picture and never to the rules.</summary>
    public sealed class CameraFeel
    {
        private const float NoiseSpeed = 24f;
        private const float ZoomRecoverTime = 0.22f;

        private readonly FeelProfile _profile;
        private readonly ShakeTrauma _trauma = new();
        private float _time;
        private float _zoomPunch;

        public CameraFeel(FeelProfile profile) => _profile = profile;

        /// <summary>Turned off by the player: no shake, zoom stays.</summary>
        public bool ShakeEnabled { get; set; } = true;

        public Vector2 Offset { get; private set; }

        public float Degrees { get; private set; }

        public float Zoom => 1f + _zoomPunch;

        public void Reset()
        {
            _trauma.Reset();
            _zoomPunch = 0f;
        }

        public void AddTrauma(float amount) => _trauma.Add(amount);

        public void Punch(float zoom) => _zoomPunch += zoom;

        public void Tick(float dt, float intake)
        {
            _time += dt * NoiseSpeed;
            _trauma.Tick(dt);
            _zoomPunch = Smoothing.Towards(_zoomPunch, 0f, dt, ZoomRecoverTime);

            float enabled = ShakeEnabled ? 1f : 0f;
            float distance = (_trauma.Strength * _profile.MaxShakeOffset + intake * _profile.IntakeShake) * enabled;
            Offset = new Vector2(Noise(0f), Noise(10f)) * distance;
            Degrees = Noise(20f) * _trauma.Strength * _profile.MaxShakeDegrees * enabled;
        }

        /// <summary>-1..1</summary>
        private float Noise(float row) => Mathf.Clamp(Mathf.PerlinNoise(_time, row) * 2f - 1f, -1f, 1f);
    }
}
