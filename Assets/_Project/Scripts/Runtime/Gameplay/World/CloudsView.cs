using _Project.Simulation;
using UnityEngine;

namespace _Project.World
{
    /// <summary>
    /// Clouds far behind the game. The perspective of the camera makes them drift slower than the obstacles: the
    /// cheapest way to see both the depth and the climb.
    /// </summary>
    public sealed class CloudsView : MonoBehaviour
    {
        private const float GoldenShare = 0.6180339f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private MeshRenderer[] clouds;
        [Tooltip("Space above and below the screen where a cloud may jump to its next place.")]
        [SerializeField] private float margin = 4f;
        [Tooltip("How much lighter than the sky.")]
        [SerializeField] [Range(0f, 1f)] private float whiteness = 0.16f;

        private MaterialPropertyBlock _properties;
        private SkyPalette _sky;

        private void Awake() => _properties = new MaterialPropertyBlock();

        public void Tint(in SkyPalette sky) => _sky = sky;

        /// <summary>
        /// A cloud repeats forever along the climb. Its place depends only on the camera, so a restart needs no reset.
        /// </summary>
        public void Render(GameCamera gameCamera)
        {
            for (int i = 0; i < clouds.Length; i++)
            {
                Transform cloud = clouds[i].transform;
                float depth = cloud.position.z;
                ViewBounds view = gameCamera.ScreenAt(depth);
                float period = (view.HalfSize.y + margin) * 2f;
                float home = period * i / clouds.Length;
                float row = Mathf.Round((view.Center.y - home) / period);
                float side = Mathf.Repeat((i + row * clouds.Length) * GoldenShare, 1f) * 2f - 1f;
                float height = home + row * period;
                cloud.position = new Vector3(view.Center.x + side * view.HalfSize.x, height, depth);
                Paint(clouds[i], (height - view.Bottom) / (view.HalfSize.y * 2f));
            }
        }

        /// <summary>A cloud is a little lighter than the sky right behind it.</summary>
        /// <param name="height">Place on the screen, 0 is the bottom.</param>
        private void Paint(MeshRenderer cloud, float height)
        {
            _properties.SetColor(BaseColorId, Color.Lerp(_sky.At(height), Color.white, whiteness));
            cloud.SetPropertyBlock(_properties);
        }
    }
}
