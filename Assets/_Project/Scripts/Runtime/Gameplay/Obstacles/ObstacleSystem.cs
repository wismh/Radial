using System;
using System.Collections.Generic;
using _Project.Content;
using _Project.Fragments;
using _Project.Levels;
using _Project.Simulation;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Obstacles
{
    /// <summary>
    /// White bodies from spawn to the last fragment: starts and moves them, hands their poses to the fragment
    /// simulation and shrinks their colliders after bites.
    /// </summary>
    public sealed class ObstacleSystem
    {
        /// <summary>Rebuilding a collider is the expensive part, ten times per second is enough for the eye.</summary>
        private const float ColliderInterval = 0.1f;

        private readonly ShapeCatalog _catalog;
        private readonly EdgeMeshLibrary _edges;
        private readonly FragmentSimulation _fragments;
        private readonly ObstacleView.Pool _views;
        private readonly List<Obstacle> _obstacles = new();
        private readonly Stack<Obstacle> _spare = new();
        private readonly List<RectInt> _rects = new();
        private readonly bool[] _cells = new bool[4096];

        private float _untilColliders;

        public ObstacleSystem(
            ShapeCatalog catalog, EdgeMeshLibrary edges, FragmentSimulation fragments, ObstacleView.Pool views)
        {
            _catalog = catalog;
            _edges = edges;
            _fragments = fragments;
            _views = views;
        }

        /// <summary>The hole took the first bite of an obstacle at this point.</summary>
        public event Action<float2> Touched;

        public event Action<ObstacleOutcome> Finished;

        public int Count => _obstacles.Count;

        public void Spawn(ObstacleDefinition definition, float blockBottom, int block)
        {
            SlicedShape shape = _catalog.Get(definition.ShapeId);
            var home = new Vector2(definition.Position.X, definition.Position.Y + blockBottom);
            ObstacleView view = _views.Spawn();
            view.Show(shape, home, definition.Rotation);

            if (!_fragments.TrySpawn(shape.Fragments, _edges.OffsetOf(shape), view.Pose, out int owner))
            {
                throw new InvalidOperationException("The fragment buffer is full: raise its capacity in the config.");
            }

            Obstacle obstacle = _spare.Count > 0 ? _spare.Pop() : new Obstacle();
            obstacle.Definition = definition;
            obstacle.Shape = shape;
            obstacle.View = view;
            obstacle.Home = home;
            obstacle.Owner = owner;
            obstacle.Block = block;
            obstacle.SecondsOnScreen = 0f;
            obstacle.MotionTime = 0f;
            obstacle.IsActive = false;
            obstacle.IsTouched = false;
            obstacle.IsDissolved = false;
            obstacle.NeedsCollider = false;
            _obstacles.Add(obstacle);
        }

        public void Clear()
        {
            foreach (Obstacle obstacle in _obstacles)
            {
                _views.Despawn(obstacle.View);
                _spare.Push(obstacle);
            }

            _obstacles.Clear();
            _fragments.Clear();
        }

        /// <summary>Call before the physics step: starts obstacles and sets speeds of the moving ones.</summary>
        public void Drive(in ViewBounds view, float2 balloon, float dt)
        {
            foreach (Obstacle obstacle in _obstacles)
            {
                if (obstacle.IsDissolved)
                {
                    continue;
                }

                if (!obstacle.IsActive)
                {
                    TryActivate(obstacle, view, balloon, dt);
                }

                if (obstacle.IsActive && obstacle.Definition.Body == BodyKind.Kinematic)
                {
                    Move(obstacle, dt);
                }
            }
        }

        /// <summary>Call after the physics step.</summary>
        public void SendPoses()
        {
            foreach (Obstacle obstacle in _obstacles)
            {
                if (!obstacle.IsDissolved)
                {
                    _fragments.SetPose(obstacle.Owner, obstacle.View.Pose);
                }
            }
        }

        /// <summary>Call after the fragment step: reacts to bites and lets finished obstacles go.</summary>
        public void Settle(float2 hole, float dt)
        {
            _untilColliders -= dt;
            bool rebuild = _untilColliders <= 0f;

            if (rebuild)
            {
                _untilColliders = ColliderInterval;
            }

            for (int i = _obstacles.Count - 1; i >= 0; i--)
            {
                Obstacle obstacle = _obstacles[i];
                OwnerTally tally = _fragments.Tally(obstacle.Owner);

                if (!obstacle.IsTouched && tally.IsTouched)
                {
                    obstacle.IsTouched = true;
                    obstacle.View.HideWhole();
                    Touched?.Invoke(PointOfContact(obstacle, hole));
                }

                obstacle.NeedsCollider |= tally.Bitten;

                if (tally.Alive == 0)
                {
                    Finish(i, tally);
                }
                else if (tally.Attached == 0 && !obstacle.IsDissolved)
                {
                    obstacle.IsDissolved = true;
                    obstacle.View.Dissolve();
                }
                else if (rebuild && obstacle.NeedsCollider && !obstacle.IsDissolved)
                {
                    RebuildCollider(obstacle, tally.Attached);
                }
            }
        }

        private static void TryActivate(Obstacle obstacle, in ViewBounds view, float2 balloon, float dt)
        {
            Vector2 position = obstacle.View.Body.position;

            if (position.y > view.Top)
            {
                return;
            }

            obstacle.SecondsOnScreen += dt;
            float distance = position.y - balloon.y;
            ObstacleDefinition definition = obstacle.Definition;

            if (!definition.Activation.IsMet(obstacle.SecondsOnScreen, distance, obstacle.IsTouched))
            {
                return;
            }

            obstacle.IsActive = true;

            if (definition.Body == BodyKind.Dynamic)
            {
                obstacle.View.Release(definition.Gravity);
            }
        }

        /// <summary>
        /// Kinematic bodies get a speed, not a new position: this way they push dynamic ones like real things.
        /// </summary>
        private static void Move(Obstacle obstacle, float dt)
        {
            if (obstacle.Definition.Motion.Type == MotionType.None)
            {
                return;
            }

            obstacle.MotionTime += dt;
            MotionOffset offset = MotionCurve.Evaluate(obstacle.Definition.Motion, obstacle.MotionTime);
            Rigidbody2D body = obstacle.View.Body;
            Vector2 target = obstacle.Home + new Vector2(offset.X, offset.Y);
            body.linearVelocity = (target - body.position) / dt;
            body.angularVelocity = (obstacle.Definition.Rotation + offset.Degrees - body.rotation) / dt;
        }

        private void Finish(int index, in OwnerTally tally)
        {
            Obstacle obstacle = _obstacles[index];
            _obstacles[index] = _obstacles[_obstacles.Count - 1];
            _obstacles.RemoveAt(_obstacles.Count - 1);
            _fragments.Despawn(obstacle.Owner);
            _views.Despawn(obstacle.View);
            _spare.Push(obstacle);
            Finished?.Invoke(new ObstacleOutcome(obstacle.Block, tally.IsFullyAbsorbed));
        }

        private void RebuildCollider(Obstacle obstacle, int attached)
        {
            SlicedShape shape = obstacle.Shape;
            IReadOnlyList<FragmentSeed> seeds = shape.Fragments;
            Array.Clear(_cells, 0, shape.Grid.x * shape.Grid.y);

            for (int i = 0; i < seeds.Count; i++)
            {
                Vector2Int cell = seeds[i].Cell;
                _cells[cell.y * shape.Grid.x + cell.x] = _fragments.IsAttached(obstacle.Owner, i);
            }

            RectMerger.Merge(_cells, shape.Grid, _rects);
            obstacle.View.SetBittenCollider(shape, _rects, attached);
            obstacle.NeedsCollider = false;
        }

        private static float2 PointOfContact(Obstacle obstacle, float2 hole)
        {
            float2 position = obstacle.View.Pose.Position;
            float2 toHole = hole - position;
            float reach = math.min(math.length(toHole), math.cmax((float2)(Vector2)obstacle.Shape.Whole.bounds.extents));
            return position + math.normalizesafe(toHole) * reach;
        }
    }
}
