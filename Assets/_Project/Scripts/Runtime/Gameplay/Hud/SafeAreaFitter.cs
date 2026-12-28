using UnityEngine;

namespace _Project.Hud
{
    /// <summary>Keeps children away from notches and rounded corners.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform _rect;
        private Rect _applied;
        private Vector2Int _screen;

        private void Awake() => _rect = GetComponent<RectTransform>();

        private void Update()
        {
            var screen = new Vector2Int(Screen.width, Screen.height);

            if (_applied == Screen.safeArea && _screen == screen)
            {
                return;
            }

            _applied = Screen.safeArea;
            _screen = screen;
            _rect.anchorMin = new Vector2(_applied.xMin / screen.x, _applied.yMin / screen.y);
            _rect.anchorMax = new Vector2(_applied.xMax / screen.x, _applied.yMax / screen.y);
        }
    }
}
