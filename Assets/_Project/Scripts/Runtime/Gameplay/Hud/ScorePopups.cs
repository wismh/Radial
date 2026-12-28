using System.Collections.Generic;
using _Project.Scoring;
using _Project.World;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Project.Hud
{
    /// <summary>Leaves a trail of numbers where the hole feeds.</summary>
    public sealed class ScorePopups
    {
        private const float Scatter = 0.9f;
        private const float BiggestStream = 1.8f;
        private const int StreamForBiggest = 30;
        private const float ObstacleSize = 2f;
        private const float BlockSize = 3f;

        // In front of the matter, whatever flies there.
        private const float Gap = 1f;

        private readonly PopupBatcher _stream;

        // A cube is only a few fragments: without this a wall of cubes would bury itself under "+5".
        private readonly PopupBatcher _obstacles = new();
        private readonly ScorePopupView.Pool _pool;
        private readonly GameCamera _camera;
        private readonly PopupPalette _palette;
        private readonly List<ScorePopupView> _shown = new();

        public ScorePopups(
            PopupBatcher stream, ScorePopupView.Pool pool, GameCamera camera, PopupPalette palette)
        {
            _stream = stream;
            _pool = pool;
            _camera = camera;
            _palette = palette;
        }

        public void Clear()
        {
            foreach (ScorePopupView popup in _shown)
            {
                _pool.Despawn(popup);
            }

            _shown.Clear();
            _obstacles.Reset();
        }

        public void AddObstacle(int points) => _obstacles.Add(points);

        public void ShowBlock(int points, float2 position) => Show(points, BlockSize, position);

        public void Tick(float dt, float2 hole)
        {
            if (_obstacles.TryTake(dt, _shown.Count, out int bonus))
            {
                Show(bonus, ObstacleSize, hole + (float2)(Random.insideUnitCircle * Scatter));
            }

            if (_stream.TryTake(dt, _shown.Count, out int points))
            {
                float size = Mathf.Lerp(1f, BiggestStream, Mathf.InverseLerp(1f, StreamForBiggest, points));
                Show(points, size, hole + (float2)(Random.insideUnitCircle * Scatter) + new float2(0f, 1.2f));
            }

            for (int i = _shown.Count - 1; i >= 0; i--)
            {
                if (!_shown[i].Tick(dt))
                {
                    _pool.Despawn(_shown[i]);
                    _shown.RemoveAt(i);
                }
            }
        }

        private void Show(int points, float size, float2 position)
        {
            ScorePopupView popup = _pool.Spawn();
            Transform camera = _camera.Transform;
            popup.transform.SetParent(camera, false);
            Vector3 local = camera.InverseTransformPoint(_camera.InFrontOf(position, Gap));
            popup.Show(points, _palette.Random(), size, local);
            _shown.Add(popup);
        }
    }
}
