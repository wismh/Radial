using _Project.Feel;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Hole
{
    /// <summary>
    /// Draws the hole: a flat quad for the field, because the field is a rule and not a thing, and a funnel with a
    /// rim. Everything speeds up and swells with the intake.
    /// </summary>
    public sealed class HoleView : MonoBehaviour
    {
        /// <summary>Outer radius of the funnel model.</summary>
        public const float ModelRadius = 1.2f;

        private const float ImpactRecoverTime = 0.09f;

        private static readonly int SizesId = Shader.PropertyToID("_Sizes");
        private static readonly int PhasesId = Shader.PropertyToID("_Phases");
        private static readonly int ShapeId = Shader.PropertyToID("_Shape");
        private static readonly int AxisId = Shader.PropertyToID("_Axis");
        private static readonly int StateId = Shader.PropertyToID("_State");

        [SerializeField] private MeshRenderer field;
        [SerializeField] private MeshRenderer funnel;
        [SerializeField] private float margin = 0.5f;
        [Header("Calm / feeding")]
        [SerializeField] private Vector2 spinPerSecond = new(1.2f, 2.5f);
        [SerializeField] private Vector2 rimPulsePerSecond = new(2.5f, 4f);
        [SerializeField] private float swell = 0.08f;
        [Header("Waves of the field")]
        [SerializeField] private float waveSeconds = 0.45f;

        private MaterialPropertyBlock _properties;
        private float _spin;
        private float _pulse;
        private float _wave;
        private Vector2 _squashAxis = Vector2.right;
        private float _squash;

        private void Awake() => _properties = new MaterialPropertyBlock();

        /// <summary>Flattens the disc against a wall for a moment.</summary>
        public void Squash(Vector2 normal, float amount)
        {
            _squashAxis = normal.normalized;
            _squash = Mathf.Max(_squash, amount);
        }

        /// <param name="alarm">0..1, the hole is about to leave the screen.</param>
        /// <param name="lean">Way of the core per unit of depth.</param>
        public void Render(HoleController hole, float intake, float alarm, float2 lean, float dt)
        {
            float pulseSpeed = Mathf.Lerp(rimPulsePerSecond.x, rimPulsePerSecond.y, intake) * (alarm > 0f ? 2f : 1f);
            _spin = Mathf.Repeat(_spin + Mathf.Lerp(spinPerSecond.x, spinPerSecond.y, intake) * dt, 1f);
            _pulse = Mathf.Repeat(_pulse + pulseSpeed * dt, 1f);
            _wave = Mathf.Repeat(_wave + dt / waveSeconds, 1f);
            _squash = Smoothing.Towards(_squash, 0f, dt, ImpactRecoverTime);

            float extent = (hole.FieldRadius + margin) * 2f;
            float disc = hole.DiscRadius * hole.Size * (1f + swell * intake);
            transform.position = new Vector3(hole.Position.x, hole.Position.y, 0f);
            field.transform.localScale = new Vector3(extent, extent, 1f);

            _properties.SetVector(SizesId, new Vector4(hole.FieldRadius, disc, extent, hole.Size));
            _properties.SetVector(PhasesId, new Vector4(_wave, 0f, 0f, 0f));
            _properties.SetVector(ShapeId, new Vector4(disc / ModelRadius, _spin, _pulse, _squash));
            _properties.SetVector(AxisId, new Vector4(_squashAxis.x, _squashAxis.y, lean.x, lean.y));
            _properties.SetVector(StateId, new Vector4(intake, alarm, 0f, 0f));
            field.SetPropertyBlock(_properties);
            funnel.SetPropertyBlock(_properties);
        }
    }
}
