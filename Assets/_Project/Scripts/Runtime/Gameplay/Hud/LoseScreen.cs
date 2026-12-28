using _Project.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Project.Hud
{
    public sealed class LoseScreen : PopScreen
    {
        [SerializeField] private TMP_Text reason;
        [SerializeField] private TMP_Text progress;
        [SerializeField] private Button retry;

        private IRunState _run;
        private GameFlow _flow;

        [Inject]
        public void Construct(IRunState run, GameFlow flow)
        {
            _run = run;
            _flow = flow;
        }

        private void Start() => retry.onClick.AddListener(_flow.LoadCurrentLevel);

        protected override void OnDestroy()
        {
            base.OnDestroy();
            retry.onClick.RemoveListener(_flow.LoadCurrentLevel);
        }

        public override void OnOpen()
        {
            base.OnOpen();
            reason.text = _run.LossReason == LossReason.BalloonHit
                ? "A fragment hit the balloon"
                : "The black hole was left behind";
            progress.SetText("{0}%", Mathf.FloorToInt(_run.Progress * 100f));
        }
    }
}
