using _Project.Feel;
using MyToolkit.Audio;
using MyToolkit.Save;
using Zenject;

namespace _Project.Save
{
    /// <summary>Three switches of the pause screen: remembers them and passes them to the systems.</summary>
    public sealed class PlayerSettings : IInitializable
    {
        private readonly ISaveService<GameSaveState> _save;
        private readonly IAudioVolume _volume;
        private readonly HapticScheduler _haptics;
        private readonly CameraFeel _camera;

        public PlayerSettings(
            ISaveService<GameSaveState> save, IAudioVolume volume, HapticScheduler haptics, CameraFeel camera)
        {
            _save = save;
            _volume = volume;
            _haptics = haptics;
            _camera = camera;
        }

        public bool IsSoundOn => _save.State.IsSoundOn;

        public bool IsVibrationOn => _save.State.IsVibrationOn;

        public bool IsShakeOn => _save.State.IsShakeOn;

        public void Initialize() => Apply();

        public void SetSound(bool isOn)
        {
            _save.State.IsSoundOn = isOn;
            Store();
        }

        public void SetVibration(bool isOn)
        {
            _save.State.IsVibrationOn = isOn;
            Store();
        }

        public void SetShake(bool isOn)
        {
            _save.State.IsShakeOn = isOn;
            Store();
        }

        private void Store()
        {
            Apply();
            _save.RequestSave();
        }

        private void Apply()
        {
            _volume.SetMasterVolume(IsSoundOn ? 1f : 0f);
            _haptics.Enabled = IsVibrationOn;
            _camera.ShakeEnabled = IsShakeOn;
        }
    }
}
