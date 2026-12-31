using Unity.Mathematics;
using UnityEngine;

namespace _Project.Hole
{
    /// <summary>
    /// Draws the hole: a flat quad for the field, because the field is a rule and not a thing, and a funnel with a
    /// rim. Everything speeds up with the intake, but the size never changes: it is the promise of what is safe.
    /// </summary>
    public sealed class HoleView : MonoBehaviour
    {
        /// <summary>Outer radius of the funnel model.</summary>
        public const float ModelRadius = 1.2f;

        private static readonly int SizesId = Shader.PropertyToID("_Sizes");
        private static readonly int ShapeId = Shader.PropertyToID("_Shape");
        private static readonly int LeanId = Shader.PropertyToID("_Lean");

        [SerializeField] private MeshRenderer field;
        [SerializeField] private MeshRenderer funnel;
        [Tooltip("Room for the glow outside the ring. Every bit of it is blended over the screen.")]
        [SerializeField] private float glowMargin = 0.3f;
        [Header("Calm / feeding")]
        [SerializeField] private Vector2 spinPerSecond = new(1.2f, 2.5f);
        [SerializeField] private Vector2 rimPulsePerSecond = new(2.5f, 4f);
        [Header("Waves of the field")]
        [SerializeField] private float waveSeconds = 0.45f;

        private MaterialPropertyBlock _properties;
        private float _spin;
        private float _pulse;
        private float _wave;

        private void Awake() => _properties = new MaterialPropertyBlock();

        /// <param name="lean">Way of the core per unit of depth.</param>
        public void Render(HoleController hole, float intake, float2 lean, float dt)
        {
            _spin = Mathf.Repeat(_spin + Mathf.Lerp(spinPerSecond.x, spinPerSecond.y, intake) * dt, 1f);
            _pulse = Mathf.Repeat(_pulse + Mathf.Lerp(rimPulsePerSecond.x, rimPulsePerSecond.y, intake) * dt, 1f);
            _wave = Mathf.Repeat(_wave + dt / waveSeconds, 1f);

            float extent = (hole.FieldRadius + glowMargin) * 2f;
            transform.position = new Vector3(hole.Position.x, hole.Position.y, 0f);
            field.transform.localScale = new Vector3(extent, extent, 1f);

            _properties.SetVector(SizesId, new Vector4(hole.FieldRadius, hole.DiscRadius, extent, _wave));
            _properties.SetVector(ShapeId, new Vector4(hole.DiscRadius / ModelRadius, _spin, _pulse, intake));
            _properties.SetVector(LeanId, new Vector4(lean.x, lean.y, 0f, 0f));
            field.SetPropertyBlock(_properties);
            funnel.SetPropertyBlock(_properties);
        }
    }
}
