using _Project.World;
using MyToolkit.Audio;
using MyToolkit.ParticleFx;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Feel
{
    /// <summary>Finds the row for an event and hands its parts to camera, haptics, sound, clock and particles.</summary>
    public sealed class FeelDirector
    {
        // Particles start in front of the matter they come from.
        private const float ParticleGap = 0.35f;

        private readonly FeelProfile _profile;
        private readonly CameraFeel _camera;
        private readonly HapticScheduler _haptics;
        private readonly ISfxPlayer _sfx;
        private readonly WorldClock _clock;
        private readonly IParticleFxSpawnService<FxId> _fx;
        private readonly PentatonicLadder _ladder = new();

        public FeelDirector(
            FeelProfile profile,
            CameraFeel camera,
            HapticScheduler haptics,
            ISfxPlayer sfx,
            WorldClock clock,
            IParticleFxSpawnService<FxId> fx)
        {
            _profile = profile;
            _camera = camera;
            _haptics = haptics;
            _sfx = sfx;
            _clock = clock;
            _fx = fx;
        }

        public void Tick(float dt) => _ladder.Tick(dt);

        public void React(FeelEvent feelEvent, float2 position)
        {
            foreach (FeelReaction reaction in _profile.Reactions)
            {
                if (reaction.Event == feelEvent)
                {
                    Apply(reaction, new Vector3(position.x, position.y, -ParticleGap));
                }
            }
        }

        private void Apply(in FeelReaction reaction, Vector3 position)
        {
            _camera.AddTrauma(reaction.Trauma);
            _camera.Punch(reaction.Zoom);
            _haptics.Request(reaction.Haptic);
            _clock.HitStop(reaction.HitStopSeconds);
            PlaySound(reaction);

            if (reaction.Fx != FxId.None)
            {
                _fx.SpawnParticle(reaction.Fx, position);
            }
        }

        /// <summary>The sound is optional: some rows only shake.</summary>
        private void PlaySound(in FeelReaction reaction)
        {
            if (reaction.Sound == null)
            {
                return;
            }

            if (reaction.IsMelodic)
            {
                float pitch = _ladder.Next();
                _sfx.PlaySfx(reaction.Sound.Clip, reaction.Sound.Volume, new Vector2(pitch, pitch));
            }
            else
            {
                _sfx.PlaySfx(reaction.Sound);
            }
        }
    }
}
