using System.Collections.Generic;

namespace _Project.Editor.Slicing
{
    /// <summary>
    /// Shapes of the game. To add one: write a line here and run Tools/Radial/Rebuild Shapes, or select any flat mesh
    /// and use Assets/Radial/Slice Mesh Into Shape.
    /// </summary>
    public static class ShapeRecipeBook
    {
        public static IReadOnlyList<ShapeRecipe> All { get; } = new[]
        {
            ShapeRecipe.Box("tile", 1.35f, 1.35f),
            ShapeRecipe.Box("cube", 0.52f, 0.52f, 0f),
            ShapeRecipe.Box("slab", 4.16f, 4.16f, 0.12f),
            ShapeRecipe.Box("brick", 2.6f, 0.78f),
            ShapeRecipe.Box("beam", 3.64f, 0.52f),
            ShapeRecipe.Box("beam_short", 1.82f, 0.52f),
            ShapeRecipe.Box("ray", 3.38f, 0.52f),
            ShapeRecipe.Circle("ball_s", 0.45f),
            ShapeRecipe.Circle("ball_m", 0.78f),
            ShapeRecipe.Circle("ball_l", 1.56f),
            ShapeRecipe.Polygon("hex", 6, 0.8f),
            ShapeRecipe.Polygon("triangle", 3, 1.05f),
            ShapeRecipe.Cross("cross", 1.82f, 0.52f),
            ShapeRecipe.Bracket("bracket", 1.82f, 3.12f, 0.52f),
        };
    }
}
