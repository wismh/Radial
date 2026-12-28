using System;
using UnityEngine;

namespace _Project.Content
{
    /// <summary>Convex polygon, counter-clockwise, at most eight corners: the limit of Box2D.</summary>
    [Serializable]
    public struct ColliderPart
    {
        public Vector2[] Points;
    }
}
