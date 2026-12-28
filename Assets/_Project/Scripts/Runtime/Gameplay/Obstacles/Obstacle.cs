using _Project.Content;
using _Project.Levels;
using UnityEngine;

namespace _Project.Obstacles
{
    /// <summary>State of one obstacle that is in the world now.</summary>
    internal sealed class Obstacle
    {
        public ObstacleDefinition Definition;
        public SlicedShape Shape;
        public ObstacleView View;
        public Vector2 Home;

        /// <summary>Range of fragments in the simulation.</summary>
        public int Owner;
        public int Block;

        public float SecondsOnScreen;
        public float MotionTime;
        public bool IsActive;
        public bool IsTouched;
        public bool IsDissolved;
        public bool NeedsCollider;
    }
}
