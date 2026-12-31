using System;
using UnityEngine;

namespace _Project.World
{
    [Serializable]
    public struct SkyPalette
    {
        public Color Top;
        public Color Middle;
        public Color Bottom;
        [Tooltip("Slight tint of the white obstacles.")]
        public Color Matter;
        [Tooltip("Colour of the sides turned away from the light.")]
        public Color Air;

        /// <param name="height">0 is the bottom of the screen, 1 is the top.</param>
        public readonly Color At(float height) => height > 0.5f
            ? Color.Lerp(Middle, Top, height * 2f - 1f)
            : Color.Lerp(Bottom, Middle, height * 2f);
    }
}
