using UnityEngine;

namespace _Project.Controls
{
    /// <summary>What the player does with a finger.</summary>
    public interface IHoleInput
    {
        /// <summary>The finger came down on the field (not on a button) in this frame.</summary>
        bool Pressed { get; }

        /// <summary>Way of the finger since the last frame in pixels, zero while it is up.</summary>
        Vector2 Drag { get; }
    }
}
