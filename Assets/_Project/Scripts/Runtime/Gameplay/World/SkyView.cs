using _Project.Simulation;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.World
{
    /// <summary>
    /// Background and the colours that follow from it. Every level has its own palette, a cleared block sends a wave of
    /// light over the sky.
    /// </summary>
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class SkyView : MonoBehaviour
    {
        private static readonly int TopId = Shader.PropertyToID("_Top");
        private static readonly int MiddleId = Shader.PropertyToID("_Middle");
        private static readonly int BottomId = Shader.PropertyToID("_Bottom");
        private static readonly int WaveId = Shader.PropertyToID("_Wave");
        private static readonly int ViewId = Shader.PropertyToID("_View");
        private static readonly int MatterId = Shader.PropertyToID("_RadialMatter");
        private static readonly int AirId = Shader.PropertyToID("_RadialAir");

        [SerializeField] private CloudsView clouds;
        [SerializeField] private SkyPalette[] palettes;
        [SerializeField] private float waveSpeed = 22f;
        [SerializeField] private float waveSeconds = 0.9f;
        [Tooltip("Extra size, so shake and zoom-out never show the edge.")]
        [SerializeField] private float overscan = 1.3f;

        private MeshRenderer _renderer;
        private MaterialPropertyBlock _properties;
        private float2 _waveCenter;
        private float _waveAge = float.MaxValue;

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
            _properties = new MaterialPropertyBlock();
        }

        public void SetLevel(int levelIndex)
        {
            SkyPalette palette = palettes[levelIndex % palettes.Length];
            _properties.SetColor(TopId, palette.Top);
            _properties.SetColor(MiddleId, palette.Middle);
            _properties.SetColor(BottomId, palette.Bottom);
            Shader.SetGlobalColor(MatterId, palette.Matter);
            Shader.SetGlobalColor(AirId, palette.Air);
            clouds.Tint(palette);
        }

        public void SendWave(float2 center)
        {
            _waveCenter = center;
            _waveAge = 0f;
        }

        public void Render(GameCamera gameCamera, float dt)
        {
            // The quad fills the plane of the rules, but it is drawn first and without depth: everything is before it.
            ViewBounds view = gameCamera.ScreenAt(0f);
            _waveAge = Mathf.Min(_waveAge + dt, waveSeconds);
            float waveStrength = 1f - _waveAge / waveSeconds;

            transform.position = new Vector3(view.Center.x, view.Center.y, 0f);
            transform.localScale = new Vector3(view.HalfSize.x * 2f * overscan, view.HalfSize.y * 2f * overscan, 1f);
            _properties.SetVector(
                WaveId, new Vector4(_waveCenter.x, _waveCenter.y, _waveAge * waveSpeed, waveStrength));
            _properties.SetVector(ViewId, new Vector4(view.Center.y, view.HalfSize.y, 0f, 0f));
            _renderer.SetPropertyBlock(_properties);
            clouds.Render(gameCamera);
        }
    }
}
