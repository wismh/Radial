using TMPro;
using UnityEngine;

namespace _Project.Hud
{
    /// <summary>
    /// Average frames per second and the longest frame of the last half a second. Only in builds made with
    /// <c>RADIAL_FPS</c>: a development build would show the speed of the profiler hooks, not of the game.
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class FpsCounterView : MonoBehaviour
    {
        [SerializeField] private float period = 0.5f;

        private TMP_Text _label;
        private float _time;
        private float _longest;
        private int _frames;

        private void Awake()
        {
            _label = GetComponent<TMP_Text>();
#if !RADIAL_FPS
            gameObject.SetActive(false);
#endif
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _time += dt;
            _longest = Mathf.Max(_longest, dt);
            _frames++;

            if (_time < period)
            {
                return;
            }

            _label.SetText("{0} fps  max {1:1} ms", Mathf.RoundToInt(_frames / _time), _longest * 1000f);
            _time = 0f;
            _longest = 0f;
            _frames = 0;
        }
    }
}
