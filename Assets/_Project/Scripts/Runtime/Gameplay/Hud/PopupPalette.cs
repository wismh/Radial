using System;
using UnityEngine;

namespace _Project.Hud
{
    [Serializable]
    public sealed class PopupPalette
    {
        [SerializeField] private Color[] colors;

        public Color Random() => colors[UnityEngine.Random.Range(0, colors.Length)];
    }
}
