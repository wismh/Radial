using _Project.Feel;
using _Project.Run;
using _Project.Scoring;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Project.Hud
{
    /// <summary>Score, progress and the pause button. Follows the run, never changes it.</summary>
    public sealed class HudView : MonoBehaviour
    {
        private const float CountTime = 0.08f;
        private const float BounceSize = 0.06f;
        private const float BounceTime = 0.12f;

        [SerializeField] private TMP_Text score;
        [SerializeField] private TMP_Text percent;
        [SerializeField] private Image progressFill;
        [SerializeField] private RectTransform progressHandle;
        [SerializeField] private Button pauseButton;

        private IRunState _run;
        private ScoreCounter _counter;
        private GameFlow _flow;
        private float _shownScore;
        private int _writtenScore = -1;
        private int _writtenPercent = -1;
        private float _bounce;

        [Inject]
        public void Construct(IRunState run, ScoreCounter counter, GameFlow flow)
        {
            _run = run;
            _counter = counter;
            _flow = flow;
        }

        private void Start() => pauseButton.onClick.AddListener(_flow.Pause);

        private void OnDestroy() => pauseButton.onClick.RemoveListener(_flow.Pause);

        private void Update()
        {
            ShowScore(Time.unscaledDeltaTime);
            ShowProgress();
        }

        private void ShowScore(float dt)
        {
            int target = _counter.Score;
            _shownScore = target < _shownScore ? target : Smoothing.Towards(_shownScore, target, dt, CountTime);
            int rounded = Mathf.Abs(target - _shownScore) < 0.5f ? target : Mathf.FloorToInt(_shownScore);

            if (rounded != _writtenScore)
            {
                _bounce = rounded > _writtenScore ? BounceSize : 0f;
                _writtenScore = rounded;
                score.SetText("{0}", rounded);
            }

            _bounce = Smoothing.Towards(_bounce, 0f, dt, BounceTime);
            score.transform.localScale = Vector3.one * (1f + _bounce);
        }

        private void ShowProgress()
        {
            float progress = _run.Progress;
            int whole = Mathf.FloorToInt(progress * 100f);
            progressFill.fillAmount = progress;
            progressHandle.anchorMin = progressHandle.anchorMax = new Vector2(progress, 0.5f);

            if (whole != _writtenPercent)
            {
                _writtenPercent = whole;
                percent.SetText("{0}%", whole);
            }
        }
    }
}
