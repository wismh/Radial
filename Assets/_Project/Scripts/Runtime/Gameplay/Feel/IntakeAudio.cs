using System;
using MyToolkit.Audio;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace _Project.Feel
{
    /// <summary>
    /// Sound of the stream: grains whose pace and pitch follow the intake, and a hum below them. A sound per fragment
    /// would be noise, so grains are spaced in time.
    /// </summary>
    public sealed class IntakeAudio : IInitializable, IDisposable
    {
        private const float Threshold = 0.03f;
        private const float SlowInterval = 0.13f;
        private const float FastInterval = 0.06f;
        private const float SemitonesAtFull = 5f;

        private readonly FeelProfile _profile;
        private readonly ISfxPlayer _sfx;
        private readonly ILoopingSfxPlayer _loops;

        private LoopingSfxHandle _hum;
        private float _untilCrunch;

        public IntakeAudio(FeelProfile profile, ISfxPlayer sfx, ILoopingSfxPlayer loops)
        {
            _profile = profile;
            _sfx = sfx;
            _loops = loops;
        }

        public void Initialize()
        {
            _hum = _loops.CreateLoopingSfxHandle();
            _loops.PlayLoopingSfx(_hum, _profile.Hum.Clip, 0f, 1f, 0f);
        }

        public void Dispose() => _loops.ReleaseLoopingSfxHandle(_hum, 0f);

        public void Tick(float dt, float intake)
        {
            float pitch = Mathf.Pow(2f, SemitonesAtFull * intake / 12f);
            _loops.SetLoopingSfxVolume(_hum, _profile.Hum.Volume * intake);
            _loops.SetLoopingSfxPitch(_hum, pitch);
            _untilCrunch -= dt;

            if (intake < Threshold || _untilCrunch > 0f)
            {
                return;
            }

            _untilCrunch = Mathf.Lerp(SlowInterval, FastInterval, intake);
            AudioClip clip = _profile.Crunches[Random.Range(0, _profile.Crunches.Count)];
            float volume = _profile.CrunchVolume * Mathf.Lerp(0.45f, 1f, intake);
            _sfx.PlaySfx(clip, volume, new Vector2(pitch * 0.94f, pitch * 1.06f));
        }
    }
}
