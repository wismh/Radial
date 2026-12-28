#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;

namespace _Project.Feel
{
    /// <summary>
    /// Short pulses with amplitude through VibrationEffect (API 26+). Phones without amplitude control get pulses that
    /// are shorter when they should be weaker.
    /// </summary>
    public sealed class AndroidHaptics : IHapticDevice, System.IDisposable
    {
        private const int ApiWithAmplitude = 26;

        private readonly AndroidJavaObject _vibrator;
        private readonly AndroidJavaClass _effects;
        private readonly bool _hasVibrator;
        private readonly bool _hasAmplitude;

        public AndroidHaptics()
        {
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            _hasVibrator = _vibrator != null && _vibrator.Call<bool>("hasVibrator");

            using var version = new AndroidJavaClass("android.os.Build$VERSION");

            if (_hasVibrator && version.GetStatic<int>("SDK_INT") >= ApiWithAmplitude)
            {
                _effects = new AndroidJavaClass("android.os.VibrationEffect");
                _hasAmplitude = _vibrator.Call<bool>("hasAmplitudeControl");
            }
        }

        public void Vibrate(HapticKind kind, int milliseconds, float strength)
        {
            if (!_hasVibrator)
            {
                return;
            }

            long length = _hasAmplitude ? milliseconds : Mathf.Max(8, Mathf.RoundToInt(milliseconds * strength));

            if (_effects == null)
            {
                _vibrator.Call("vibrate", length);
                return;
            }

            int amplitude = _hasAmplitude ? Mathf.Clamp(Mathf.RoundToInt(strength * 255f), 1, 255) : -1;
            using AndroidJavaObject effect =
                _effects.CallStatic<AndroidJavaObject>("createOneShot", length, amplitude);
            _vibrator.Call("vibrate", effect);
        }

        public void Dispose()
        {
            _effects?.Dispose();
            _vibrator?.Dispose();
        }

        /// <summary>
        /// Never called. Unity adds the VIBRATE permission to the manifest when it finds Handheld.Vibrate in the code.
        /// </summary>
        [UnityEngine.Scripting.Preserve]
        private static void RequestPermission() => Handheld.Vibrate();
    }
}
#endif
