using Cysharp.Threading.Tasks;
using DG.Tweening;
using MyToolkit.UI;
using UnityEngine;

namespace _Project.Hud
{
    /// <summary>Base of the screens over the game: fades in while the content springs up.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class PopScreen : BaseScreen
    {
        [SerializeField] private RectTransform content;

        private CanvasGroup _group;

        public override ScreenLayer Layer => ScreenLayer.Overlay;

        protected virtual void Awake() => _group = GetComponent<CanvasGroup>();

        protected virtual void OnDestroy() => KillTweens();

        public override void OnOpen()
        {
            KillTweens();
            _group.alpha = 0f;
            content.localScale = Vector3.one * 0.85f;
            _group.DOFade(1f, 0.18f).SetUpdate(true);
            content.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public override UniTask OnClose()
        {
            KillTweens();
            return UniTask.CompletedTask;
        }

        private void KillTweens()
        {
            content.DOKill();
            _group.DOKill();
        }
    }
}
