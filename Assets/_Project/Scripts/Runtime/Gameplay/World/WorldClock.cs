using UnityEngine;

namespace _Project.World
{
    /// <summary>
    /// Time of the game world. Pause and hit-stop live here and not in Time.timeScale, so UI keeps its own pace.
    /// </summary>
    public sealed class WorldClock
    {
        /// <summary>A longer frame slows the world down instead of letting bodies jump.</summary>
        public const float LongestFrame = 0.05f;

        private float _hitStopLeft;

        public bool IsPaused { get; set; }

        public void HitStop(float seconds) => _hitStopLeft = Mathf.Max(_hitStopLeft, seconds);

        public void Reset()
        {
            _hitStopLeft = 0f;
            IsPaused = false;
        }

        /// <summary>World seconds that pass in a frame.</summary>
        public float Advance(float realSeconds)
        {
            if (IsPaused)
            {
                return 0f;
            }

            float frozen = Mathf.Min(_hitStopLeft, realSeconds);
            _hitStopLeft -= frozen;
            return Mathf.Min(realSeconds - frozen, LongestFrame);
        }
    }
}
