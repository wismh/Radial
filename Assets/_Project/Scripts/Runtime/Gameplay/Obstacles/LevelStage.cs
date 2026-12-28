using System;
using System.Collections.Generic;
using _Project.Levels;
using _Project.Simulation;

namespace _Project.Obstacles
{
    /// <summary>
    /// Puts a level into the world block by block: a block appears just above the screen and its walls leave just
    /// below it.
    /// </summary>
    public sealed class LevelStage : IDisposable
    {
        private const float Margin = 1f;

        private readonly ObstacleSystem _obstacles;
        private readonly WallField _walls;
        private readonly WallView.Pool _wallViews;
        private readonly List<(int Block, float Top, WallView View)> _shownWalls = new();
        private readonly List<BlockProgress> _blocks = new();

        private LevelPlan _plan;
        private float _bottom;
        private int _next;

        public LevelStage(ObstacleSystem obstacles, WallField walls, WallView.Pool wallViews)
        {
            _obstacles = obstacles;
            _walls = walls;
            _wallViews = wallViews;
            _obstacles.Finished += OnObstacleFinished;
        }

        /// <summary>Every fragment of a block went into the hole.</summary>
        public event Action BlockCleared;

        /// <summary>World height where the level ends.</summary>
        public float Top => _bottom + _plan.Length;

        public void Dispose() => _obstacles.Finished -= OnObstacleFinished;

        public void Load(LevelPlan plan, float bottom)
        {
            Clear();
            _plan = plan;
            _bottom = bottom;
        }

        public void Step(in ViewBounds view)
        {
            while (_next < _plan.Blocks.Count && _bottom + _plan.Blocks[_next].Bottom < view.Top + Margin)
            {
                Show(_next);
                _next++;
            }

            for (int i = _shownWalls.Count - 1; i >= 0; i--)
            {
                if (_shownWalls[i].Top < view.Bottom - Margin)
                {
                    _wallViews.Despawn(_shownWalls[i].View);
                    _walls.RemoveBlock(_shownWalls[i].Block);
                    _shownWalls.RemoveAt(i);
                }
            }
        }

        private void Clear()
        {
            foreach ((int _, float _, WallView view) in _shownWalls)
            {
                _wallViews.Despawn(view);
            }

            _shownWalls.Clear();
            _walls.Clear();
            _obstacles.Clear();
            _blocks.Clear();
            _next = 0;
        }

        private void Show(int index)
        {
            PlacedBlock placed = _plan.Blocks[index];
            float bottom = _bottom + placed.Bottom;
            _blocks.Add(new BlockProgress { Left = placed.Block.Obstacles.Count, IsClean = true });

            foreach (WallDefinition wall in placed.Block.Walls)
            {
                WallView view = _wallViews.Spawn();
                _walls.Add(index, view.Place(wall, bottom));
                _shownWalls.Add((index, bottom + placed.Block.Height, view));
            }

            foreach (ObstacleDefinition obstacle in placed.Block.Obstacles)
            {
                _obstacles.Spawn(obstacle, bottom, index);
            }
        }

        private void OnObstacleFinished(ObstacleOutcome outcome)
        {
            BlockProgress progress = _blocks[outcome.Block];
            progress.Left--;
            progress.IsClean &= outcome.IsFullyAbsorbed;
            _blocks[outcome.Block] = progress;

            if (progress.Left == 0 && progress.IsClean)
            {
                BlockCleared?.Invoke();
            }
        }

        private struct BlockProgress
        {
            public int Left;
            public bool IsClean;
        }
    }
}
