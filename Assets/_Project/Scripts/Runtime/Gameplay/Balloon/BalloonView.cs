using _Project.Simulation;
using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Balloon
{
    /// <summary>
    /// The balloon the player protects. Its place is set by the camera; swaying, fear and the fall are only drawn, so
    /// the hitbox stays honest.
    /// </summary>
    public sealed class BalloonView : MonoBehaviour
    {
        [Header("Parts")]
        [SerializeField] private Transform body;
        [SerializeField] private Transform envelope;
        [SerializeField] private Transform basket;
        [SerializeField] private SpriteRenderer shield;
        [Header("Hitbox: 15 % smaller than the picture")]
        [SerializeField] private Vector2 envelopeCenter = new(0f, 0.2f);
        [SerializeField] private float envelopeRadius = 0.41f;
        [SerializeField] private Vector2 basketCenter = new(0f, -0.52f);
        [SerializeField] private float basketRadius = 0.16f;
        [Header("Idle")]
        [SerializeField] private float swayDegrees = 2.5f;
        [SerializeField] private float swaySeconds = 2.2f;
        [SerializeField] private float driftHeight = 0.06f;
        [SerializeField] private float basketDelay = 0.1f;
        [Header("Fear")]
        [SerializeField] private float trembleDistance = 0.035f;
        [SerializeField] private Color calmShield = new(0.894f, 1f, 0.729f, 0.75f);
        [SerializeField] private Color scaredShield = new(1f, 0.35f, 0.25f, 1f);

        private float _time;
        private bool _isPopped;
        private Sequence _fall;

        public float2 Position => new(transform.position.x, transform.position.y);

        public BalloonShape Hitbox => new()
        {
            Envelope = Position + (float2)envelopeCenter,
            EnvelopeRadius = envelopeRadius,
            Basket = Position + (float2)basketCenter,
            BasketRadius = basketRadius,
        };

        private void OnDestroy() => _fall?.Kill();

        public void ResetState()
        {
            _fall?.Kill();
            _isPopped = false;
            body.localPosition = Vector3.zero;
            envelope.localScale = Vector3.one;
            envelope.gameObject.SetActive(true);
            shield.gameObject.SetActive(true);
        }

        public void Place(Vector2 position) => transform.position = position;

        /// <param name="fear">0..1, how close the nearest dangerous fragment is.</param>
        public void Render(float fear, float dt)
        {
            if (_isPopped)
            {
                return;
            }

            _time += dt;
            float tremble = fear * trembleDistance;
            var shake = new Vector2(Mathf.Sin(_time * 71f), Mathf.Sin(_time * 83f + 1f)) * tremble;
            body.localPosition = new Vector3(shake.x, Sway(_time * 0.7f) * driftHeight + shake.y, 0f);
            body.localRotation = Quaternion.Euler(0f, 0f, Sway(_time) * swayDegrees);

            float lag = Sway(_time - basketDelay) - Sway(_time);
            basket.localRotation = Quaternion.Euler(0f, 0f, lag * swayDegrees * 4f);
            shield.color = Color.Lerp(calmShield, scaredShield, fear);
        }

        /// <summary>The envelope bursts, the basket falls out of the screen.</summary>
        public void Pop()
        {
            _isPopped = true;
            shield.gameObject.SetActive(false);
            envelope.gameObject.SetActive(false);
            _fall = DOTween.Sequence()
                .Append(body.DOLocalMoveY(0.5f, 0.18f).SetEase(Ease.OutQuad))
                .Append(body.DOLocalMoveY(-12f, 0.9f).SetEase(Ease.InQuad))
                .Join(body.DOLocalRotate(new Vector3(0f, 0f, 220f), 0.9f, RotateMode.LocalAxisAdd));
        }

        private float Sway(float time) => Mathf.Sin(time * 2f * Mathf.PI / swaySeconds);
    }
}
