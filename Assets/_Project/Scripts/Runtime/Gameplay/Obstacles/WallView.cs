using _Project.Levels;
using _Project.Simulation;
using UnityEngine;
using Zenject;

namespace _Project.Obstacles
{
    /// <summary>
    /// Dark wall. The picture, the collider for white bodies and the segment for the hole and fragments all come from
    /// the same definition.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class WallView : MonoBehaviour
    {
        public WallSegment Place(WallDefinition wall, float blockBottom)
        {
            var center = new Vector2(wall.Center.X, wall.Center.Y + blockBottom);
            var size = new Vector2(wall.Size.X, wall.Size.Y);
            transform.SetPositionAndRotation(
                new Vector3(center.x, center.y, MatterVolume.Depth * 0.5f), Quaternion.Euler(0f, 0f, wall.Rotation));
            transform.localScale = new Vector3(size.x, size.y, MatterVolume.Depth);
            return new WallSegment(center, size, wall.Rotation * Mathf.Deg2Rad);
        }

        public sealed class Pool : MonoMemoryPool<WallView>
        {
        }
    }
}
