using _Project.Feel;
using UnityEngine;

namespace _Project.Hole
{
    /// <summary>
    /// Draws the whole hole with one quad: waves, ring, rim, spiral and core live in the shader. Everything speeds up
    /// and swells with the intake.
    /// </summary>
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class HoleView : MonoBehaviour
    {
        private const float ImpactRecoverTime = 0.09f;

        private static readonly int SizesId = Shader.PropertyToID("_Sizes");
        private static readonly int PhasesId = Shader.PropertyToID("_Phases");
        private static readonly int SquashId = Shader.PropertyToID("_Squash");
        private static readonly int StateId = Shader.PropertyToID("_State");

        [SerializeField] private float margin = 0.5f;
        [Header("Calm / feeding")]
        [SerializeField] private Vector2 spinPerSecond = new(1.2f, 2.5f);
        [SerializeField] private Vector2 rimPulsePerSecond = new(2.5f, 4f);
        [SerializeField] private float swell = 0.08f;
        [Header("Waves of the field")]
        [SerializeField] private float waveSeconds = 0.45f;

        private MeshRenderer _renderer;
        private MaterialPropertyBlock _properties;
        private float _spin;
        private float _pulse;
        private float _wave;
        private Vector2 _squashAxis;
        private float _squash;

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
            _properties = new MaterialPropertyBlock();
        }

        /// <summary>Flattens the disc against a wall for a moment.</summary>
        public void Squash(Vector2 normal, float amount)
        {
            _squashAxis = normal.normalized;
            _squash = Mathf.Max(_squash, amount);
        }

        /// <param name="alarm">0..1, the hole is about to leave the screen.</param>
        public void Render(HoleController hole, float intake, float alarm, float dt)
        {
            float pulseSpeed = Mathf.Lerp(rimPulsePerSecond.x, rimPulsePerSecond.y, intake) * (alarm > 0f ? 2f : 1f);
            _spin = Mathf.Repeat(_spin + Mathf.Lerp(spinPerSecond.x, spinPerSecond.y, intake) * dt, 1f);
            _pulse = Mathf.Repeat(_pulse + pulseSpeed * dt, 1f);
            _wave = Mathf.Repeat(_wave + dt / waveSeconds, 1f);
            _squash = Smoothing.Towards(_squash, 0f, dt, ImpactRecoverTime);

            float extent = (hole.FieldRadius + margin) * 2f;
            float disc = hole.DiscRadius * hole.Size * (1f + swell * intake);
            transform.position = new Vector3(hole.Position.x, hole.Position.y, 0f);
            transform.localScale = new Vector3(extent, extent, 1f);

            _properties.SetVector(SizesId, new Vector4(hole.FieldRadius, disc, extent, hole.Size));
            _properties.SetVector(PhasesId, new Vector4(_spin, _pulse, _wave, 0f));
            _properties.SetVector(SquashId, new Vector4(_squashAxis.x, _squashAxis.y, _squash, 0f));
            _properties.SetVector(StateId, new Vector4(intake, alarm, 0f, 0f));
            _renderer.SetPropertyBlock(_properties);
        }
    }
}
