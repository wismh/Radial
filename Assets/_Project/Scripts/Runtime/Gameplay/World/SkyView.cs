using _Project.Simulation;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.World
{
    /// <summary>
    /// Background: a calm gradient with slow haze that shows the climb. The hole bends it like a lens, a cleared block
    /// sends a wave of light over it.
    /// </summary>
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class SkyView : MonoBehaviour
    {
        private const int LevelsPerPalette = 5;

        private static readonly int TopId = Shader.PropertyToID("_Top");
        private static readonly int MiddleId = Shader.PropertyToID("_Middle");
        private static readonly int BottomId = Shader.PropertyToID("_Bottom");
        private static readonly int HoleId = Shader.PropertyToID("_Hole");
        private static readonly int WaveId = Shader.PropertyToID("_Wave");
        private static readonly int ViewId = Shader.PropertyToID("_View");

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
            SkyPalette palette = palettes[levelIndex / LevelsPerPalette % palettes.Length];
            _properties.SetColor(TopId, palette.Top);
            _properties.SetColor(MiddleId, palette.Middle);
            _properties.SetColor(BottomId, palette.Bottom);
            clouds.Tint(palette);
        }

        public void SendWave(float2 center)
        {
            _waveCenter = center;
            _waveAge = 0f;
        }

        public void Render(GameCamera gameCamera, float2 hole, float lens, float dt)
        {
            // The quad fills the plane of the rules, but it is drawn first and without depth: everything is before it.
            ViewBounds view = gameCamera.ScreenAt(0f);
            _waveAge = Mathf.Min(_waveAge + dt, waveSeconds);
            float waveStrength = 1f - _waveAge / waveSeconds;

            transform.position = new Vector3(view.Center.x, view.Center.y, 0f);
            transform.localScale = new Vector3(view.HalfSize.x * 2f * overscan, view.HalfSize.y * 2f * overscan, 1f);
            _properties.SetVector(HoleId, new Vector4(hole.x, hole.y, lens, 0f));
            _properties.SetVector(
                WaveId, new Vector4(_waveCenter.x, _waveCenter.y, _waveAge * waveSpeed, waveStrength));
            _properties.SetVector(ViewId, new Vector4(view.Center.y, view.HalfSize.y, 0f, 0f));
            _renderer.SetPropertyBlock(_properties);
            clouds.Render(gameCamera);
        }
    }
}
