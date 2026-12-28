using _Project.Run;
using _Project.Save;
using _Project.Scoring;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Project.Hud
{
    public sealed class FinishScreen : PopScreen
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text score;
        [SerializeField] private TMP_Text best;
        [SerializeField] private Button next;

        private IRunState _run;
        private ScoreCounter _counter;
        private PlayerProgress _progress;
        private GameFlow _flow;

        [Inject]
        public void Construct(IRunState run, ScoreCounter counter, PlayerProgress progress, GameFlow flow)
        {
            _run = run;
            _counter = counter;
            _progress = progress;
            _flow = flow;
        }

        private void Start() => next.onClick.AddListener(_flow.LoadCurrentLevel);

        protected override void OnDestroy()
        {
            base.OnDestroy();
            next.onClick.RemoveListener(_flow.LoadCurrentLevel);
        }

        public override void OnOpen()
        {
            base.OnOpen();
            title.SetText("Level {0} complete", _run.LevelIndex + 1);
            score.SetText("{0}", _counter.Score);

            if (_flow.IsNewBest)
            {
                best.text = "New best!";
            }
            else
            {
                best.SetText("Best {0}", _progress.BestScore(_run.LevelIndex));
            }
        }
    }
}
