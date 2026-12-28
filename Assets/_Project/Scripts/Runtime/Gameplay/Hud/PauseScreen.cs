using _Project.Run;
using _Project.Save;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Project.Hud
{
    public sealed class PauseScreen : PopScreen
    {
        [SerializeField] private Button resume;
        [SerializeField] private Button restart;
        [SerializeField] private Toggle sound;
        [SerializeField] private Toggle vibration;
        [SerializeField] private Toggle shake;

        private GameFlow _flow;
        private PlayerSettings _settings;

        [Inject]
        public void Construct(GameFlow flow, PlayerSettings settings)
        {
            _flow = flow;
            _settings = settings;
        }

        private void Start()
        {
            resume.onClick.AddListener(_flow.Resume);
            restart.onClick.AddListener(_flow.LoadCurrentLevel);
            sound.onValueChanged.AddListener(_settings.SetSound);
            vibration.onValueChanged.AddListener(_settings.SetVibration);
            shake.onValueChanged.AddListener(_settings.SetShake);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            resume.onClick.RemoveListener(_flow.Resume);
            restart.onClick.RemoveListener(_flow.LoadCurrentLevel);
            sound.onValueChanged.RemoveListener(_settings.SetSound);
            vibration.onValueChanged.RemoveListener(_settings.SetVibration);
            shake.onValueChanged.RemoveListener(_settings.SetShake);
        }

        public override void OnOpen()
        {
            base.OnOpen();
            sound.SetIsOnWithoutNotify(_settings.IsSoundOn);
            vibration.SetIsOnWithoutNotify(_settings.IsVibrationOn);
            shake.SetIsOnWithoutNotify(_settings.IsShakeOn);
        }
    }
}
