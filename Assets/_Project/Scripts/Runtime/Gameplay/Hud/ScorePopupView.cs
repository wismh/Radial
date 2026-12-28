using TMPro;
using UnityEngine;
using Zenject;

namespace _Project.Hud
{
    /// <summary>A number that pops in with a spring, floats up and fades.</summary>
    [RequireComponent(typeof(TextMeshPro))]
    public sealed class ScorePopupView : MonoBehaviour
    {
        private const float PopSeconds = 0.15f;
        private const float Overshoot = 1.15f;
        private const float FadeFrom = 0.55f;

        [SerializeField] private float lifeSeconds = 1f;
        [SerializeField] private float riseSpeed = 0.55f;
        [SerializeField] private float maxTilt = 8f;

        private TextMeshPro _text;
        private float _age;
        private float _size;

        private void Awake() => _text = GetComponent<TextMeshPro>();

        /// <param name="localPosition">Relative to the camera: numbers stay where the hole was on the screen.</param>
        public void Show(int points, Color color, float size, Vector3 localPosition)
        {
            _age = 0f;
            _size = size;
            _text.SetText("+{0}", points);
            _text.color = color;
            transform.localPosition = localPosition;
            transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-maxTilt, maxTilt));
            Apply();
        }

        /// <returns>False when the number is gone.</returns>
        public bool Tick(float dt)
        {
            _age += dt;
            transform.localPosition += new Vector3(0f, riseSpeed * dt, 0f);
            Apply();
            return _age < lifeSeconds;
        }

        private void Apply()
        {
            float pop = _age < PopSeconds * 0.6f
                ? Mathf.Lerp(0f, Overshoot, _age / (PopSeconds * 0.6f))
                : Mathf.Lerp(Overshoot, 1f, (_age - PopSeconds * 0.6f) / (PopSeconds * 0.4f));
            transform.localScale = Vector3.one * (_size * pop);
            _text.alpha = 1f - Mathf.InverseLerp(lifeSeconds * FadeFrom, lifeSeconds, _age);
        }

        public sealed class Pool : MonoMemoryPool<ScorePopupView>
        {
        }
    }
}
