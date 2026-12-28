using _Project.Run;
using UnityEngine;
using Zenject;

namespace _Project.Hud
{
    /// <summary>Red glow at the bottom while a wall drags the hole off the screen.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class EdgeWarningView : MonoBehaviour
    {
        [SerializeField] private float blinksPerSecond = 2.5f;

        private CanvasGroup _group;
        private RunReferee _referee;

        [Inject]
        public void Construct(RunReferee referee) => _referee = referee;

        private void Awake() => _group = GetComponent<CanvasGroup>();

        private void Update()
        {
            float blink = 0.75f + 0.25f * Mathf.Sin(Time.time * blinksPerSecond * 2f * Mathf.PI);
            float target = Mathf.Clamp01(_referee.ExitAlarm * 1.5f) * blink;
            _group.alpha = Mathf.MoveTowards(_group.alpha, target, Time.deltaTime * 6f);
        }
    }
}
