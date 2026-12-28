using _Project.Run;
using TMPro;
using UnityEngine;
using Zenject;

namespace _Project.Hud
{
    /// <summary>Lies over the ready level. Does not catch touches: the first drag already plays.</summary>
    public sealed class StartScreen : PopScreen
    {
        [SerializeField] private TMP_Text level;

        private IRunState _run;

        [Inject]
        public void Construct(IRunState run) => _run = run;

        public override void OnOpen()
        {
            base.OnOpen();
            level.SetText("Level {0}", _run.LevelIndex + 1);
        }
    }
}
